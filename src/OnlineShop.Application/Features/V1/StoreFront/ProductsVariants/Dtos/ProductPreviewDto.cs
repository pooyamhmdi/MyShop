namespace OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Dtos;

public record ProductPreviewDto(
    long VariantId,
    long ProductId,
    string DisplayName,
    decimal Price,
    string? MainImageUrl
);
