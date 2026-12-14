using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.Products.Commands.AddProduct;

public record AddProductCommand(
    string Name,
    string Description,
    long BrandId,
    IReadOnlyCollection<long> CategoryIds
) : IRequest<long>;
