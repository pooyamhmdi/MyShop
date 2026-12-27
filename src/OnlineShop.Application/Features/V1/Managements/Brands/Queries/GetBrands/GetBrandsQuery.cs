using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrands.Dtos;
using OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrands.Enums;

public record GetBrandsQuery(
    string? SearchTerm,
    int? Id,
    bool? IsDeleted,
    BrandSortBy? SortBy,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<PagedResult<BrandPreviewDto>>;