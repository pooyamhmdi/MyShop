using MediatR;
using OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetProductVariantDetails.Dtos;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Queries.GetProductVariantDetails;

public record GetProductVariantDetailsQuery(long VariantId)
    : IRequest<GetProductVariantDetailsDto?>;