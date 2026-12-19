namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantPreviews.Dtos;

public record ProductVariantPreviewFilter(
    string? SearchTerm = null,
    long? ProductId = null,
    long? BrandId = null,
    long? CategoryId = null,
    ProductVariantPreviewSortBy? SortBy = null
);