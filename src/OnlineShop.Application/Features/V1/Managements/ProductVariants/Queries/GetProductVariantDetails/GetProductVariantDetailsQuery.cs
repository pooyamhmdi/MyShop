using MediatR;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantDetails.Dtos;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantDetails;

public record GetProductVariantDetailsQuery(long VariantId)
    : IRequest<ProductVariantDetailsDto>;