using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Api.Controllers.Requests.Managements.Brands;
using OnlineShop.Api.Responses;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Features.V1.Managements.Brands.Commands.AddBrand;
using OnlineShop.Application.Features.V1.Managements.Brands.Commands.DeleteBrand;
using OnlineShop.Application.Features.V1.Managements.Brands.Commands.RestoreBrand;
using OnlineShop.Application.Features.V1.Managements.Brands.Commands.UpdateBrand;
using OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrandDetails;
using OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrandDetails.Dtos;
using OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrands.Dtos;
using OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrands.Enums;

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

    [HttpGet]
    public async Task<IActionResult> GetBrands(
        [FromQuery] string? searchTerm,
        [FromQuery] int? id,
        [FromQuery] bool? isDeleted,
        [FromQuery] BrandSortBy? sortBy,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new GetBrandsQuery(
            searchTerm,
            id,
            isDeleted,
            sortBy,
            pageNumber,
            pageSize
        );

        var result = await _sender.Send(query, cancellationToken);

        var response = new ApiResponse<PagedResult<BrandPreviewDto>>
        {
            Success = true,
            Message = "Brands retrieved successfully.",
            Data = result
        };

        return Ok(response);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetBrandDetails(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        var query = new GetBrandDetailsQuery(id);

        var result = await _sender.Send(query, cancellationToken);

        var response = new ApiResponse<BrandDetailsDto>
        {
            Success = true,
            Message = "Brand details retrieved successfully.",
            Data = result
        };

        return Ok(response);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> UpdateBrand(
        [FromRoute] int id,
        [FromBody] UpdateBrandRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateBrandCommand(
            id,
            request.Name
        );

        var result = await _sender.Send(command, cancellationToken);

        var response = new ApiResponse<bool>
        {
            Success = result,
            Message = "Brand updated successfully.",
            Data = result
        };

        return Ok(response);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteBrand(
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteBrandCommand(id);

        var result = await _sender.Send(command, cancellationToken);

        var response = new ApiResponse<bool>
        {
            Success = result,
            Message = "Brand deleted successfully.",
            Data = result
        };

        return Ok(response);
    }

    [HttpPatch("{id:long}/restore")]
    public async Task<IActionResult> RestoreBrand(
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        var command = new RestoreBrandCommand(id);

        var result = await _sender.Send(command, cancellationToken);

        var response = new ApiResponse<bool>
        {
            Success = result,
            Message = "Brand restored successfully.",
            Data = result
        };

        return Ok(response);
    }
}