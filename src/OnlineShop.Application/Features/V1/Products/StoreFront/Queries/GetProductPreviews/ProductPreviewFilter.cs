namespace OnlineShop.Application.Features.V1.Products.StoreFront.Queries.GetProductPreviews;

public record ProductPreviewFilter(
    string? SearchTerm = null,
    long? BrandId = null,
    long? CategoryId = null,
    ProductPreviewSortBy? SortBy = null
);