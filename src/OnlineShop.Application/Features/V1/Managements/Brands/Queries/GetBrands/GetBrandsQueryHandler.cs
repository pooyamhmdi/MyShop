using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Extensions;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrands.Dtos;
using OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrands.Enums;
using OnlineShop.Domain.Entities.brand;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrands;

public class GetBrandsQueryHandler
    : IRequestHandler<GetBrandsQuery, PagedResult<BrandPreviewDto>>
{
    private readonly IApplicationDbContext _context;

    public GetBrandsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<BrandPreviewDto>> Handle(
        GetBrandsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.Brands
            .IgnoreQueryFilters()
            .AsNoTracking();

        if (request.Id.HasValue)
        {
            query = query.Where(x => x.Id == request.Id.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var normalizedSearchTerm = request.SearchTerm.Trim();

            query = query.Where(x =>
                x.Name.Contains(normalizedSearchTerm));
        }

        if (request.IsDeleted.HasValue)
        {
            query = query.Where(x =>
                x.IsDeleted == request.IsDeleted.Value);
        }

        query = ApplySorting(query, request.SortBy);

        var result = query.Select(x => new BrandPreviewDto(
            x.Id,
            x.Name,
            x.IsDeleted,
            x.Products.Count()
        ));

        return await result.PaginateAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);
    }

    private IQueryable<Brand> ApplySorting(
        IQueryable<Brand> query,
        BrandSortBy? sortBy)
    {
        return sortBy switch
        {
            BrandSortBy.Newest =>
                query.OrderBy(x => x.IsDeleted)
                     .ThenByDescending(x => x.CreatedOn)
                     .ThenBy(x => x.Id),

            BrandSortBy.Oldest =>
                query.OrderBy(x => x.IsDeleted)
                     .ThenBy(x => x.CreatedOn)
                     .ThenBy(x => x.Id),

            BrandSortBy.MostProducts =>
                query.OrderBy(x => x.IsDeleted)
                     .ThenByDescending(x => x.Products.Count())
                     .ThenBy(x => x.Id),

            BrandSortBy.LeastProducts =>
                query.OrderBy(x => x.IsDeleted)
                     .ThenBy(x => x.Products.Count())
                     .ThenBy(x => x.Id),

            _ =>
                query.OrderBy(x => x.IsDeleted)
                     .ThenBy(x => x.Id)
        };
    }
}
