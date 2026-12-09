using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Controllers.Requests;
using OnlineShop.Api.Controllers.Requests.Managements.Products;
using OnlineShop.Api.Controllers.Requests.Shared;
using OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductPreviews;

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
}