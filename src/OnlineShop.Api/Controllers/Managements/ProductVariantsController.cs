
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Controllers.Requests.Managements.ProductVariants;
using OnlineShop.Api.Controllers.Requests.Shared;
using OnlineShop.Api.Mappers;
using OnlineShop.Api.Responses;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.AddProductVariant;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.DeleteProductVariant;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.UpdateProductVariant;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantDetails;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantDetails.Dtos;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantPreviews;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantPreviews.Dtos;

namespace OnlineShop.Api.Controllers.Managements;

[ApiController]
[Route("api/management")]
public class ProductVariantsController : ControllerBase
{
    private readonly ISender _sender;

    public ProductVariantsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("products/{productId:long}/variants")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(26L * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 5L * 1024 * 1024)]
    public async Task<IActionResult> AddProductVariant(
        long productId,
        [FromForm] AddProductVariantRequest request,
        CancellationToken cancellationToken)
    {
        var images = ProductImageUploadMapper.Map(
            request.Images ?? new List<AddImageRequest>());

        var specificationValues = SpecificationValueMapper.Map(
            request.SpecificationValues ?? new List<SpecificationValueRequest>());

        try
        {
            var command = new AddProductVariantCommand(
                productId,
                request.Name,
                request.SKU,
                request.PurchasePrice,
                request.Price,
                request.Stock,
                specificationValues,
                images
            );

            var result = await _sender.Send(command, cancellationToken);

            var response = new ApiResponse<long>
            {
                Success = true,
                Message = "The product variant was successfully registered.",
                Data = result
            };

            return StatusCode(StatusCodes.Status201Created, response);
        }
        finally
        {
            foreach (var image in images)
            {
                await image.Content.DisposeAsync();
            }
        }
    }

    [HttpPut("variants/{variantId:long}")]
    public async Task<IActionResult> UpdateProductVariant(
        long variantId,
        [FromBody] UpdateProductVariantRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductVariantCommand(
            variantId,
            request.Name,
            request.SKU,
            request.PurchasePrice,
            request.Price,
            request.Stock);

        var result = await _sender.Send(command, cancellationToken);

        var response = new ApiResponse<bool>
        {
            Success = true,
            Message = "The product variant was successfully updated.",
            Data = result
        };

        return Ok(response);
    }

    [HttpGet("variants/previews")]
    public async Task<IActionResult> GetProductVariantPreviews(
        [FromQuery] GetProductVariantPreviewsRequest request,
        CancellationToken cancellationToken)
    {
        var filter = new ProductVariantPreviewFilter(
            request.SearchTerm,
            request.ProductId,
            request.BrandId,
            request.CategoryId,
            request.SortBy);

        var query = new GetProductVariantPreviewsQuery(
            request.PageNumber,
            request.PageSize,
            filter);

        var result = await _sender.Send(query, cancellationToken);

        var response = new ApiResponse<PagedResult<ProductVariantPreviewDto>>
        {
            Success = true,
            Message = "Product variants were successfully retrieved.",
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

        var response = new ApiResponse<ProductVariantDetailsDto>
        {
            Success = true,
            Message = "Product variant details were successfully retrieved.",
            Data = result
        };

        return Ok(response);
    }

    [HttpDelete("{variantId:long}")]
    public async Task<IActionResult> DeleteProductVariant(
    long variantId,
    CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new DeleteProductVariantCommand(variantId),
            cancellationToken
        );

        var response = new ApiResponse<bool>
        {
            Success = true,
            Message = "Product variant were successfully deleted.",
            Data = result
        };
        return Ok(response);
    }
}
