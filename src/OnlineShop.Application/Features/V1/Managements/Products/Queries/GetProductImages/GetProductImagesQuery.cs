using MediatR;
using OnlineShop.Application.Features.V1.Managements.Products.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductImages;

public record GetProductImagesQuery(
    long ProductId
) : IRequest<IReadOnlyCollection<ProductImageDetailsDto>?>;
