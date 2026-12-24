using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Controllers.Requests.Managements.Brands;
using OnlineShop.Api.Responses;
using OnlineShop.Application.Features.V1.Managements.Brands.Commands.AddBrand;

namespace OnlineShop.Api.Controllers.Managements;

[ApiController]
[Route("api/management/brands")]
public class BrandsController : ControllerBase
{
    private readonly ISender _sender;

    public BrandsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> AddBrand(
        [FromBody] AddBrandRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddBrandCommand(request.Name);

        var result = await _sender.Send(command, cancellationToken);

        var response = new ApiResponse<bool>
        {
            Success = true,
            Message = "Brand was successfully registered.",
            Data = result
        };

        return StatusCode(StatusCodes.Status201Created, response);
    }
}