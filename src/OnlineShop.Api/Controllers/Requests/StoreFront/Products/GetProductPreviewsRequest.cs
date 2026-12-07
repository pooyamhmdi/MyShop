using OnlineShop.Application.Features.V1.Products.Storefront.Queries.GetProductPreviews;
using OnlineShop.Application.Features.V1.Products.StoreFront.Queries.GetProductPreviews;

namespace OnlineShop.Api.Controllers.Requests;

public record GetProductPreviewsRequest(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    long? BrandId = null,
    long? CategoryId = null,
    ProductPreviewSortBy? SortBy = null
);