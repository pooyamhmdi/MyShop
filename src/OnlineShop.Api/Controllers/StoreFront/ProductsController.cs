using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Controllers.Requests.StoreFront.Products;
using OnlineShop.Application.Features.V1.StoreFront.Products.Queries.GetProductPreviews;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Queries.GetProductPreviews;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Queries.GetProductVariantDetails;

namespace OnlineShop.Api.Controllers.StoreFront;

[ApiController]
[Route("api/storefront/products")]
public class ProductsController : ControllerBase
{
    private readonly ISender _sender;

    public ProductsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("previews")]
    public async Task<IActionResult> GetProductPreviews(
        [FromQuery] GetProductPreviewsRequest request,
        CancellationToken cancellationToken)
    {
        var filter = new ProductPreviewFilter(
            request.SearchTerm,
            request.BrandId,
            request.CategoryId,
            request.SortBy);

        var query = new GetProductPreviewsQuery(
            request.PageNumber,
            request.PageSize,
            filter);

        var result = await _sender.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("variants/{variantId:long}")]
    public async Task<IActionResult> GetProductVariantDetails(
    long variantId,
    CancellationToken cancellationToken)
    {
        var query = new GetProductVariantDetailsQuery(variantId);
        var result = await _sender.Send(query, cancellationToken);
        if (result is null)
            return NotFound();
        return Ok(result);
    }

}
