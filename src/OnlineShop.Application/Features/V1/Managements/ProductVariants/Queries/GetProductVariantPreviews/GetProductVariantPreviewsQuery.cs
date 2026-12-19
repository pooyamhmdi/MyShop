using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantPreviews.Dtos;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantPreviews;

public record GetProductVariantPreviewsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    ProductVariantPreviewFilter? Filter = null
) : IRequest<PagedResult<ProductVariantPreviewDto>>;