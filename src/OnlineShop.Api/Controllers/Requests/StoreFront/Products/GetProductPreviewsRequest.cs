using OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Queries.GetProductPreviews;

namespace OnlineShop.Api.Controllers.Requests.StoreFront.Products;

public record GetProductPreviewsRequest(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    long? BrandId = null,
    long? CategoryId = null,
    ProductPreviewSortBy? SortBy = null
);