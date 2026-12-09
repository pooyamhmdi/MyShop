using System;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Controllers.Requests.Managements.Products;
using OnlineShop.Api.Controllers.Requests.Shared;
using OnlineShop.Api.Mappers;
using OnlineShop.Api.Responses;
using OnlineShop.Application.Features.V1.Managements.Products.Commands.AddProduct;
using OnlineShop.Application.Features.V1.Managements.Products.Commands.DeleteProduct;
using OnlineShop.Application.Features.V1.Managements.Products.Commands.UpdateProduct;
using OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductDetails;
using OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductImages;
using OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductPreviews;

namespace OnlineShop.Api.Controllers.Managements;

[ApiController]
[Route("api/management/products")]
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

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetProductDetails(
        long id,
        CancellationToken cancellationToken)
    {
        var query = new GetProductDetailsQuery(id);

        var result = await _sender.Send(query, cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("{id:long}/images")]
    public async Task<IActionResult> GetProductImages(
    long id,
    CancellationToken cancellationToken)
    {
        var query = new GetProductImagesQuery(id);

        var result = await _sender.Send(query, cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(26L * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 5L * 1024 * 1024)]
    public async Task<IActionResult> AddProduct(
        [FromForm] AddProductRequest request,
        CancellationToken cancellationToken)
    {
        var images = ProductImageUploadMapper.Map(request.Images);

        try
        {
            var command = new AddProductCommand(
                request.Name,
                request.Description,
                request.BrandId,
                request.CategoryIds,
                images);

            var productId = await _sender.Send(
                command,
                cancellationToken);

            var response = new ApiResponse<long>
            {
                Success = true,
                Message = "The product was successfully registered.",
                Data = productId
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

    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateProduct(
        long id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Description,
            request.BrandId,
            request.CategoryIds);

        var result = await _sender.Send(command, cancellationToken);

        if (!result)
            return NotFound();

        var response = new ApiResponse<bool>
        {
            Success = true,
            Message = "The product was successfully updated.",
            Data = true
        };

        return Ok(response);
    }
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteProduct(
        long id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteProductCommand(id);

        var result = await _sender.Send(command, cancellationToken);

        if (!result)
            return NotFound();

        var response = new ApiResponse<bool>
        {
            Success = true,
            Message = "The product was successfully deleted.",
            Data = true
        };

        return Ok(response);
    }

}