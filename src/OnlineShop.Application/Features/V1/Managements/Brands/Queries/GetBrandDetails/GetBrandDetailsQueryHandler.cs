using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrandDetails.Dtos;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrandDetails;

public class GetBrandDetailsQueryHandler
    : IRequestHandler<GetBrandDetailsQuery, BrandDetailsDto>
{
    private readonly IApplicationDbContext _context;

    public GetBrandDetailsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BrandDetailsDto> Handle(
        GetBrandDetailsQuery request,
        CancellationToken cancellationToken)
    {
        var brand = await _context.Brands
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new BrandDetailsDto(
                x.Id,
                x.Name,
                x.IsDeleted,
                x.Products.Count(),
                x.CreatedOn,
                x.LastModifiedOn
            ))
            .SingleOrDefaultAsync(cancellationToken);

        if (brand is null)
            throw new KeyNotFoundException("Brand was not found.");

        return brand;
    }
}