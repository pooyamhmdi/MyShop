
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Extensions;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantPreviews.Dtos;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantPreviews;

public class GetProductVariantPreviewsHandler
    : IRequestHandler<GetProductVariantPreviewsQuery, PagedResult<ProductVariantPreviewDto>>
{
    private readonly IApplicationDbContext _context;

    public GetProductVariantPreviewsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ProductVariantPreviewDto>> Handle(
        GetProductVariantPreviewsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.ProductVariants.AsNoTracking();

        query = ApplySearchFilter(query, request.Filter?.SearchTerm);

        query = ApplyProductFilter(query, request.Filter?.ProductId);

        query = ApplyBrandFilter(query, request.Filter?.BrandId);

        query = await ApplyCategoryFilter(
            query,
            request.Filter?.CategoryId,
            cancellationToken);

        query = ApplySorting(query, request.Filter?.SortBy);

        var result = query.Select(v => new ProductVariantPreviewDto(
            v.Id,
            v.Name,
            v.Product.Name,
            v.Price,
            v.Stock,
            v.Images
                .OrderByDescending(i => i.IsMain)
                .ThenBy(i => i.DisplayOrder)
                .ThenBy(i => i.Id)
                .Select(i => i.ImageUrl)
                .FirstOrDefault()
        ));

        return await result.PaginateAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }

    private IQueryable<ProductVariant> ApplySearchFilter(
        IQueryable<ProductVariant> query,
        string? searchTerm)
    {
        var normalizedSearchTerm = searchTerm?.Trim();

        if (!string.IsNullOrWhiteSpace(normalizedSearchTerm))
        {
            query = query.Where(v =>
                v.Name.Contains(normalizedSearchTerm) ||
                v.Product.Name.Contains(normalizedSearchTerm) ||
                v.SKU.Contains(normalizedSearchTerm));
        }

        return query;
    }

    private IQueryable<ProductVariant> ApplyProductFilter(
        IQueryable<ProductVariant> query,
        long? productId)
    {
        if (productId.HasValue)
        {
            query = query.Where(v => v.ProductId == productId.Value);
        }

        return query;
    }

    private IQueryable<ProductVariant> ApplyBrandFilter(
        IQueryable<ProductVariant> query,
        long? brandId)
    {
        if (brandId.HasValue)
        {
            query = query.Where(v => v.Product.BrandId == brandId.Value);
        }

        return query;
    }

    private async Task<IQueryable<ProductVariant>> ApplyCategoryFilter(
        IQueryable<ProductVariant> query,
        long? categoryId,
        CancellationToken cancellationToken)
    {
        if (!categoryId.HasValue)
            return query;

        var categoryIds = new List<long> { categoryId.Value };
        var currentLevelIds = new List<long> { categoryId.Value };

        for (int level = 0; level < 4; level++)
        {
            var childIds = await _context.Categories
                .AsNoTracking()
                .Where(c =>
                    c.ParentCategoryId.HasValue &&
                    currentLevelIds.Contains(c.ParentCategoryId.Value))
                .Select(c => c.Id)
                .ToListAsync(cancellationToken);

            if (childIds.Count == 0)
                break;

            categoryIds.AddRange(childIds);
            currentLevelIds = childIds;
        }

        return query.Where(v =>
            v.Product.Categories.Any(c => categoryIds.Contains(c.CategoryId)));
    }

    private IQueryable<ProductVariant> ApplySorting(
        IQueryable<ProductVariant> query,
        ProductVariantPreviewSortBy? sortBy)
    {
        return sortBy switch
        {
            ProductVariantPreviewSortBy.Newest =>
                query.OrderByDescending(v => v.CreatedOn)
                     .ThenBy(v => v.Id),

            ProductVariantPreviewSortBy.Oldest =>
                query.OrderBy(v => v.CreatedOn)
                     .ThenBy(v => v.Id),

            ProductVariantPreviewSortBy.RecentlyUpdated =>
                query.OrderByDescending(v => v.LastModifiedOn ?? v.CreatedOn)
                     .ThenBy(v => v.Id),

            ProductVariantPreviewSortBy.Cheapest =>
                query.OrderBy(v => v.Price)
                     .ThenBy(v => v.Id),

            ProductVariantPreviewSortBy.MostExpensive =>
                query.OrderByDescending(v => v.Price)
                     .ThenBy(v => v.Id),

            ProductVariantPreviewSortBy.MostStock =>
                query.OrderByDescending(v => v.Stock)
                     .ThenBy(v => v.Id),

            ProductVariantPreviewSortBy.LeastStock =>
                query.OrderBy(v => v.Stock)
                     .ThenBy(v => v.Id),

            _ => query.OrderByDescending(v => v.CreatedOn)
                      .ThenBy(v => v.Id)
        };
    }
}
