using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Controllers.Requests.Managements.ProductVariants;
using OnlineShop.Api.Controllers.Requests.Shared;
using OnlineShop.Api.Mappers;
using OnlineShop.Api.Responses;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.AddProductVariant;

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
            request.Images ?? new List<AddProductImageRequest>());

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
}