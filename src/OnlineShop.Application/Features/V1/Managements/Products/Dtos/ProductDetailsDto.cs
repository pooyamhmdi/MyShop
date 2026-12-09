namespace OnlineShop.Application.Features.V1.Managements.Products.Dtos;

public record ProductDetailsDto(
    long ProductId,
    string Name,
    string Description,
    long BrandId,
    string BrandName,
    IReadOnlyCollection<ProductCategoryDetailsDto> Categories,
    int VariantCount,
    DateTime CreatedOn,
    DateTime? LastModifiedOn
);
