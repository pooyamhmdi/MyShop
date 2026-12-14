using MediatR;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariantImages.Queries.GetProductVariantImages.Dtos;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductVariantImages.Queries.GetProductVariantImages
{
    public record GetProductVariantImagesQuery(long VariantId)
    : IRequest<IReadOnlyList<ProductVariantImageDto>>;
}