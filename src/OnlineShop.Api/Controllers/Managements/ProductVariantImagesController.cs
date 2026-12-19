using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Controllers.Requests.Shared;
using OnlineShop.Api.Mappers;
using OnlineShop.Api.Responses;
using OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.AddVariantImages;
using OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.DeleteVariantImage;
using OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.SetMainVariantImage;
using OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Queries.GetProductVariantImages;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

[ApiController]
[Route("api/management/variants/{variantId:long}/images")]
public class ProductVariantImagesController : ControllerBase
{
    private readonly ISender _sender;

    public ProductVariantImagesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetProductVariantImages(
        long variantId,
        CancellationToken cancellationToken)
    {
        var query = new GetProductVariantImagesQuery(variantId);

        var result = await _sender.Send(query, cancellationToken);
        if (result is null)
            return NotFound();

        var response = new ApiResponse<IReadOnlyCollection<ProductImageDetailsDto>>
        {
            Success = true,
            Message = "Product variant images were successfully retrieved.",
            Data = result
        };

        return Ok(response);
    }


    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(26L * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 26L * 1024 * 1024)]
    public async Task<IActionResult> AddProductVariantImages(
        long variantId,
        [FromForm] List<AddImageRequest> images,
        CancellationToken cancellationToken)
    {
        var uploadImages = ProductImageUploadMapper.Map(images);

        try
        {
            var command = new AddVariantImagesCommand(
                variantId,
                uploadImages);

            var result = await _sender.Send(command, cancellationToken);

            if (!result)
                return NotFound();

            var response = new ApiResponse<bool>
            {
                Success = true,
                Message = "Product variant images were successfully added.",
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
    public async Task<IActionResult> SetMainVariantImage(
        long variantId,
        long imageId,
        CancellationToken cancellationToken)
    {
        var command = new SetMainVariantImageCommand(
            variantId,
            imageId);

        var result = await _sender.Send(command, cancellationToken);

        if (!result)
            return NotFound();

        var response = new ApiResponse<bool>
        {
            Success = true,
            Message = "The main product variant image was successfully updated.",
            Data = result
        };

        return Ok(response);
    }


    [HttpDelete("{imageId:long}")]
    public async Task<IActionResult> DeleteVariantImage(
        long variantId,
        long imageId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteVariantImageCommand(
            variantId,
            imageId);

        var result = await _sender.Send(command, cancellationToken);

        if (!result)
            return NotFound();

        var response = new ApiResponse<bool>
        {
            Success = true,
            Message = "The product variant image was successfully deleted.",
            Data = result
        };

        return Ok(response);
    }
}