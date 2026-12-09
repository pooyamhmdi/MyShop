using MediatR;
using OnlineShop.Application.Features.V1.Managements.Products.Dtos;

namespace OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductDetails
{
    public record GetProductDetailsQuery(
        long productId
    ) : IRequest<ProductDetailsDto?>;
}
