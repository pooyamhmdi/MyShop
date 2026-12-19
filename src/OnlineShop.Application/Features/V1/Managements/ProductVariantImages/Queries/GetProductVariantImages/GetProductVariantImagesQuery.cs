using MediatR;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Queries.GetProductVariantImages;

public record GetProductVariantImagesQuery(
    long VariantId
) : IRequest<IReadOnlyCollection<ProductImageDetailsDto>?>;