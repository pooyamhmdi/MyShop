namespace OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Queries.GetProductPreviews;

public record ProductPreviewFilter(
    string? SearchTerm = null,
    long? BrandId = null,
    long? CategoryId = null,
    ProductPreviewSortBy? SortBy = null
);
