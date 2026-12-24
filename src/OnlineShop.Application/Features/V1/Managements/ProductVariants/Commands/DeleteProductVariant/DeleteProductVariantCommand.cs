using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.DeleteProductVariant
{
    public record DeleteProductVariantCommand(long variantId)
    :IRequest<bool>;
}