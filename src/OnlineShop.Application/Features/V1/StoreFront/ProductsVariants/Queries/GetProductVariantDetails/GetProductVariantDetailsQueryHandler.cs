using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetProductVariantDetails.Dtos;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Queries.GetProductVariantDetails;

public class GetProductVariantDetailsQueryHandler
    : IRequestHandler<GetProductVariantDetailsQuery, GetProductVariantDetailsDto?>
{
    private readonly IApplicationDbContext _context;

    public GetProductVariantDetailsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetProductVariantDetailsDto?> Handle(GetProductVariantDetailsQuery request, CancellationToken cancellationToken)
    {
        var variant = await _context.ProductVariants
            .FirstOrDefaultAsync(
                x => x.Id == request.VariantId,
                cancellationToken);

        if (variant is null)
            return null;

        var specifications = await _context.VariantSpecificationValues
            .Where(x => x.ProductVariantId == request.VariantId)
            .Select(x => new VariantSpecificationDto
            {
                SpecificationId = x.SpecificationId,
                Name = x.Specification.Name,
                Type = x.Specification.Type,
                Value = x.SpecificationOption != null
                    ? x.SpecificationOption.Value
                    : x.Value ?? string.Empty
            })
            .ToListAsync(cancellationToken);

        return new GetProductVariantDetailsDto
        {
            Name = variant.Name,
            Price = variant.Price,
            VariantId = variant.Id,
            Specifications = specifications
        };
    }
}