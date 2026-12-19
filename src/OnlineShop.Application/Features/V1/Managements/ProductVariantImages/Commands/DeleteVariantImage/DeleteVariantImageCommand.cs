
using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.DeleteVariantImage;

public record DeleteVariantImageCommand(
    long VariantId,
    long ImageId
) : IRequest<bool>;
