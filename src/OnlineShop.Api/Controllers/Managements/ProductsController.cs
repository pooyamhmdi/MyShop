using MediatR;
using Microsoft.AspNetCore.Http;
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
using OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.AddProductImages;
using OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.SetMainProductImage;
using OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.DeleteProductImage;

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

        var response = new ApiResponse<object>
        {
            Success = true,
            Message = "Products were successfully retrieved.",
            Data = result
        };

        return Ok(response);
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

        var response = new ApiResponse<object>
        {
            Success = true,
            Message = "Product details were successfully retrieved.",
            Data = result
        };

        return Ok(response);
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

        var response = new ApiResponse<object>
        {
            Success = true,
            Message = "Product images were successfully retrieved.",
            Data = result
        };

        return Ok(response);
    }

    [HttpPost("{id:long}/images")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(26L * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 26L * 1024 * 1024)]
    public async Task<IActionResult> AddProductImages(
        long id,
        [FromForm] List<AddProductImageRequest> images,
        CancellationToken cancellationToken)
    {
        var uploadImages = ProductImageUploadMapper.Map(images);

        try
        {
            var command = new AddProductImagesCommand(id, uploadImages);

            var result = await _sender.Send(command, cancellationToken);

            if (!result)
                return NotFound();

            var response = new ApiResponse<bool>
            {
                Success = true,
                Message = "Product images were successfully added.",
                Data = result
            };

            return StatusCode(StatusCodes.Status201Created, response);
        }
        finally
        {
            foreach (var image in uploadImages)
            {
                await image.Content.DisposeAsync();
            }
        }
    }

    [HttpPut("{id:long}/images/{imageId:long}/main")]
    public async Task<IActionResult> SetMainProductImage(
        long id,
        long imageId,
        CancellationToken cancellationToken)
    {
        var command = new SetMainProductImageCommand(id, imageId);

        var result = await _sender.Send(command, cancellationToken);

        if (!result)
            return NotFound();

        var response = new ApiResponse<bool>
        {
            Success = true,
            Message = "The main product image was successfully updated.",
            Data = result
        };

        return Ok(response);
    }

    [HttpDelete("{id:long}/images/{imageId:long}")]
    public async Task<IActionResult> DeleteProductImage(
        long id,
        long imageId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteProductImageCommand(id, imageId);

        var result = await _sender.Send(command, cancellationToken);

        if (!result)
            return NotFound();

        var response = new ApiResponse<bool>
        {
            Success = true,
            Message = "The product image was successfully deleted.",
            Data = result
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct(
        [FromBody] AddProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddProductCommand(
            request.Name,
            request.Description,
            request.BrandId,
            request.CategoryIds);

        var productId = await _sender.Send(command, cancellationToken);

        var response = new ApiResponse<long>
        {
            Success = true,
            Message = "The product was successfully registered.",
            Data = productId
        };

        return StatusCode(StatusCodes.Status201Created, response);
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
            Data = result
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
            Data = result
        };

        return Ok(response);
    }
}
