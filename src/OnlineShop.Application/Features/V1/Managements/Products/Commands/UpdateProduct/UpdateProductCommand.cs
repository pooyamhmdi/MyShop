using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.Products.Commands.UpdateProduct;

public record UpdateProductCommand(
    long ProductId,
    string Name,
    string Description,
    long BrandId,
    IReadOnlyCollection<long> CategoryIds
) : IRequest<bool>;