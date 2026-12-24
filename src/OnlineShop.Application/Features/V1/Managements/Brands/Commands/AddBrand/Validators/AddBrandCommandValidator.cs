using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.AddBrand.Validators;

public class AddBrandCommandValidator : AbstractValidator<AddBrandCommand>
{
    private readonly IApplicationDbContext _context;

    public AddBrandCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Brand name is required.")
            .MaximumLength(100)
            .WithMessage("Brand name cannot exceed 100 characters.")
            .MustAsync(BeUniqueName)
            .WithMessage("A brand with this name already exists.");
    }

    private async Task<bool> BeUniqueName(
        string name,
        CancellationToken cancellationToken)
    {
        return !await _context.Brands
            .AnyAsync(
                x => x.Name.ToLower() == name.ToLower() && !x.IsDeleted,
                cancellationToken
            );
    }
}