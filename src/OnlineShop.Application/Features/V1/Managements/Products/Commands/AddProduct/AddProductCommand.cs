using MediatR;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.Products.Commands.AddProduct;

public record AddProductCommand(
    string Name,
    string Description,
    long BrandId,
    IReadOnlyCollection<long> CategoryIds,
    IReadOnlyCollection<ProductImageUploadDto>? Images = null
) : IRequest<long>;
