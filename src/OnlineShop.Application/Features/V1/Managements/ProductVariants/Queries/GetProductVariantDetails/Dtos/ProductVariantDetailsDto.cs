namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantDetails.Dtos;

public record ProductVariantDetailsDto(
    long Id,
    string Name,
    string SKU,
    decimal PurchasePrice,
    decimal Price,
    int Stock,
    long ProductId,
    string ProductName,
    DateTime CreatedOn,
    DateTime? LastModifiedOn
);