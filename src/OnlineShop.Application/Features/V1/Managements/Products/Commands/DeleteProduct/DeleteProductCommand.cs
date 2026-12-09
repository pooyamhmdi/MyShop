using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand(long ProductId) : IRequest<bool>;
}