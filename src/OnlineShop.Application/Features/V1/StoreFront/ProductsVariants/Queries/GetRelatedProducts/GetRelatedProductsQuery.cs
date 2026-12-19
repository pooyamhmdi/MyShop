using MediatR;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Dtos;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedProducts
{
    public record GetRelatedProductsQuery(long variantId)
    : IRequest<IReadOnlyList<ProductPreviewDto>>;
}