using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.UpdateProductVariant;

public record UpdateProductVariantCommand(
    long VariantId,
    string Name,
    string SKU,
    decimal PurchasePrice,
    decimal Price,
    int Stock
) : IRequest<bool>;