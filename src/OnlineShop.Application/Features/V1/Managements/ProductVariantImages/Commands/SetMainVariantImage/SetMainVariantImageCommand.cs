
using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.SetMainVariantImage;

public record SetMainVariantImageCommand(
    long VariantId,
    long ImageId
) : IRequest<bool>;
