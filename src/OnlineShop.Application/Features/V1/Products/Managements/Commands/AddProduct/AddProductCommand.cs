using MediatR;
using OnlineShop.Application.Features.V1.Products.Managements.Dtos;

namespace OnlineShop.Application.Features.V1.Products.Admin.Commands.AddProduct;

public record AddProductCommand(
    string Name,
    string Description,
    long BrandId,
    IReadOnlyCollection<long> CategoryIds,
    IReadOnlyCollection<ProductImageUploadDto>? Images = null
) : IRequest<long>;
