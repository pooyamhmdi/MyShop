using MediatR;
using OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedVariants.Dtos;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedVariants
{
    public record GetRelatedVariantsQuery(long VariantId)
    : IRequest<IReadOnlyList<RelatedVariantDto>>;
}