using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;


namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.DeleteBrand;

public class DeleteBrandCommandHandler
    : IRequestHandler<DeleteBrandCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteBrandCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        DeleteBrandCommand request,
        CancellationToken cancellationToken)
    {
        var brand = await _context.Brands
            .FirstOrDefaultAsync(
                x => x.Id == request.Id,
                cancellationToken);

        if (brand is null)
            throw new KeyNotFoundException("Brand was not found.");

        if (brand.IsDeleted)
            throw new InvalidOperationException(
                "Brand has already been deleted.");

        brand.IsDeleted = true;
        brand.DeletedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}