using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.SetMainProductImage;

public record SetMainProductImageCommand(
    long ProductId,
    long ImageId
) : IRequest<bool>;