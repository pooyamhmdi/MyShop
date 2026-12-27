using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.DeleteBrand.Validators;

public class DeleteBrandCommandValidator : AbstractValidator<DeleteBrandCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteBrandCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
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