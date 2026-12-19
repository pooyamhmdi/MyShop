namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantPreviews.Dtos;

public record ProductVariantPreviewDto(
    long Id,
    string Name,
    string ProductName,
    decimal Price,
    int Stock,
    string? MainImageUrl
);