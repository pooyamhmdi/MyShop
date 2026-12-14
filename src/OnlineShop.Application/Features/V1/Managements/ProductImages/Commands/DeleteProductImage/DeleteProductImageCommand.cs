using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.DeleteProductImage;

public record DeleteProductImageCommand(
    long ProductId,
    long ImageId
) : IRequest<bool>;