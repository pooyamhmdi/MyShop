using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Controllers.Requests.StoreFront.Products;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Queries.GetProductPreviews;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Queries.GetProductVariantDetails;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariantImages.Queries.GetProductVariantImages;
using OnlineShop.Application.Features.V1.StoreFront.Products.Queries.GetProductPreviews;
using OnlineShop.Api.Responses;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariantImages.Queries.GetProductVariantImages.Dtos;
using OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetProductVariantDetails.Dtos;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Dtos;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedVariants;
using OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedVariants.Dtos;
using OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedProducts;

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

        var response = new ApiResponse<PagedResult<ProductPreviewDto>>
        {
            Success = true,
            Message = "Products were successfully retrieved.",
            Data = result
        };

        return Ok(response);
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

        var response = new ApiResponse<GetProductVariantDetailsDto>
        {
            Success = true,
            Message = "Product variant details were successfully retrieved.",
            Data = result
        };

        return Ok(response);
    }

    [HttpGet("variants/{variantId:long}/images")]
    public async Task<IActionResult> GetProductVariantImages(
        long variantId,
        CancellationToken cancellationToken)
    {
        var query = new GetProductVariantImagesQuery(variantId);

        var result = await _sender.Send(query, cancellationToken);

        var response = new ApiResponse<IReadOnlyList<ProductVariantImageDto>>
        {
            Success = true,
            Message = "Product variant images were successfully retrieved.",
            Data = result
        };

        return Ok(response);
    }

    [HttpGet("variants/{variantId:long}/related")]
    public async Task<IActionResult> GetRelatedVariants(
    long variantId,
    CancellationToken cancellationToken)
    {
        var query = new GetRelatedVariantsQuery(variantId);

        var result = await _sender.Send(query, cancellationToken);

        var response = new ApiResponse<IReadOnlyList<RelatedVariantDto>>
        {
            Success = true,
            Message = "Related variants were successfully retrieved.",
            Data = result
        };
        return Ok(response);
    }

    [HttpGet("{variantId:long}/related")]
    public async Task<IActionResult> GetRelatedProducts(
    long variantId,
    CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetRelatedProductsQuery(variantId),
            cancellationToken
        );

        var response = new ApiResponse<IReadOnlyList<ProductPreviewDto?>>
        {
            Success = true,
            Message = "Related products were successfully retrieved.",
            Data = result
        };
        return Ok(response);
    }
}
