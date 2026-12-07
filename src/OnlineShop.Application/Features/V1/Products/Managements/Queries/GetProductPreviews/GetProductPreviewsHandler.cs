using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Extensions;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.V1.Products.Managements.Dtos.Product;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Features.V1.Products.Managements.Queries.GetProductPreviews
{
    public class GetProductPreviewsHandler : IRequestHandler<GetProductPreviewsQuery, PagedResult<ProductPreviewDto>>
    {
        private readonly IApplicationDbContext _context;
        public GetProductPreviewsHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<PagedResult<ProductPreviewDto>> Handle(
            GetProductPreviewsQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.Products.AsNoTracking();

            query = ApplySearchFilter(
                query,
                request.Filter?.SearchTerm);

            query = ApplyBrandFilter(
                query,
                request.Filter?.BrandId);

            query = await ApplyCategoryFilter(
                query,
                request.Filter?.CategoryId,
                cancellationToken);

            query = ApplySorting(
                query,
                request.Filter?.SortBy);

            var result = query.Select(p => new ProductPreviewDto(
                p.Id,
                p.Name,
                p.Brand.Name,

                p.Categories
                    .Select(c => c.Category.Name)
                    .ToList(),

                p.Images
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.DisplayOrder)
                    .ThenBy(i => i.Id)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault(),

                p.Variants.Count()
            ));


            return await result.PaginateAsync(
              request.PageNumber,
              request.PageSize,
              cancellationToken);
        }

        private IQueryable<Product> ApplySearchFilter(
            IQueryable<Product> query,
            string? searchTerm)
        {
            var normalizedSearchTerm = searchTerm?.Trim();

            if (!string.IsNullOrWhiteSpace(normalizedSearchTerm))
            {
                query = query.Where(p =>
                    p.Name.Contains(normalizedSearchTerm) ||
                    p.Brand.Name.Contains(normalizedSearchTerm));
            }

            return query;
        }


        private IQueryable<Product> ApplyBrandFilter(
            IQueryable<Product> query,
            long? brandId)
        {
            if (brandId.HasValue)
            {
                query = query.Where(p => p.BrandId == brandId.Value);
            }
            return query;
        }


        private async Task<IQueryable<Product>> ApplyCategoryFilter(
            IQueryable<Product> query,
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
                    .Where(c => c.ParentCategoryId.HasValue &&
                                currentLevelIds.Contains(c.ParentCategoryId.Value))
                    .Select(c => c.Id)
                    .ToListAsync(cancellationToken);

                if (childIds.Count == 0)
                    break;

                categoryIds.AddRange(childIds);
                currentLevelIds = childIds;
            }

            return query.Where(p =>
               p.Categories.Any(c => categoryIds.Contains(c.CategoryId)));
        }


        private IQueryable<Product> ApplySorting(
            IQueryable<Product> query,
            ProductPreviewSortBy? sortBy)
        {
            return sortBy switch
            {
                ProductPreviewSortBy.Newest =>
                query.OrderByDescending(p => p.CreatedOn).ThenBy(p => p.Id),
                ProductPreviewSortBy.Oldest =>
                query.OrderBy(p => p.CreatedOn).ThenBy(p => p.Id),
                ProductPreviewSortBy.RecentlyUpdated =>
                query.OrderByDescending(p => p.LastModifiedOn ?? p.CreatedOn).ThenBy(p => p.Id),
                ProductPreviewSortBy.FewestVariants =>
                query.OrderBy(p => p.Variants.Count()).ThenBy(p => p.Id),
                ProductPreviewSortBy.MostVariants =>
                query.OrderByDescending(p => p.Variants.Count()).ThenBy(p => p.Id),

                _ => query.OrderBy(p => p.Id)
            };
        }

    }
}