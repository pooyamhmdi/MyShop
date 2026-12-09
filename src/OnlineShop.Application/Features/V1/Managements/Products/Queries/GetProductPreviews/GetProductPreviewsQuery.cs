using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.V1.Managements.Products.Dtos;

namespace OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductPreviews
{
    public record GetProductPreviewsQuery(
        int PageNumber = 1,
        int PageSize = 10,
        ProductPreviewFilter? Filter = null
    ) : IRequest<PagedResult<ProductPreviewDto>>;
}
