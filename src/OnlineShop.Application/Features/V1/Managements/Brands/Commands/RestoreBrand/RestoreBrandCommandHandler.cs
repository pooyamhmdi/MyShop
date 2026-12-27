using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.RestoreBrand;

public class RestoreBrandCommandHandler
    : IRequestHandler<RestoreBrandCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public RestoreBrandCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        RestoreBrandCommand request,
        CancellationToken cancellationToken)
    {
        var brand = await _context.Brands.IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                x => x.Id == request.Id,
                cancellationToken);

        if (brand is null)
            throw new KeyNotFoundException("Brand was not found.");

        if (!brand.IsDeleted)
            throw new InvalidOperationException("Brand is not deleted.");

        brand.IsDeleted = false;
        brand.DeletedOn = null;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
