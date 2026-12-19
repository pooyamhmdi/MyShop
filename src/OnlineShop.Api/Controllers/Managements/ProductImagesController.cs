using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Controllers.Requests.Shared;
using OnlineShop.Api.Mappers;
using OnlineShop.Api.Responses;
using OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductImages;
using OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.AddProductImages;
using OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.DeleteProductImage;
using OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.SetMainProductImage;

namespace OnlineShop.Api.Controllers.Managements;

[ApiController]
[Route("api/management/products/{productId:long}/images")]
public class ProductImagesController : ControllerBase
{
    private readonly ISender _sender;

    public ProductImagesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetProductImages(
        long productId,
        CancellationToken cancellationToken)
    {
        var query = new GetProductImagesQuery(productId);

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

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(26L * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 26L * 1024 * 1024)]
    public async Task<IActionResult> AddProductImages(
        long productId,
        [FromForm]
        List<AddImageRequest> images,
        CancellationToken cancellationToken)
    {
        var uploadImages = ProductImageUploadMapper.Map(images);

        try
        {
            var command = new AddProductImagesCommand(productId, uploadImages);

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

    [HttpPut("{imageId:long}/main")]
    public async Task<IActionResult> SetMainProductImage(
        long productId,
        long imageId,
        CancellationToken cancellationToken)
    {
        var command = new SetMainProductImageCommand(productId, imageId);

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

    [HttpDelete("{imageId:long}")]
    public async Task<IActionResult> DeleteProductImage(
        long productId,
        long imageId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteProductImageCommand(productId, imageId);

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
}
