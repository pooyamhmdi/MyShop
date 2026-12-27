using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrandDetails.Validators;

public class GetBrandDetailsQueryValidator : AbstractValidator<GetBrandDetailsQuery>
{
    private readonly IApplicationDbContext _context;

    public GetBrandDetailsQueryValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.Id)
            .GreaterThan(0)
            .MustAsync(BrandExists)
            .WithMessage("Brand not found.");
    }

    private async Task<bool> BrandExists(
        long id,
        CancellationToken cancellationToken)
    {
        return await _context.Brands
            .AnyAsync(x => x.Id == id, cancellationToken);
    }
}