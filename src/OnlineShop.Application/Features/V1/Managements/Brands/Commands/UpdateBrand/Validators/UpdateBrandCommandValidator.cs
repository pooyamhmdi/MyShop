
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.UpdateBrand.Validators;

public class UpdateBrandCommandValidator : AbstractValidator<UpdateBrandCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateBrandCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Id)
            .GreaterThan(0)
            .MustAsync(BrandExists)
            .WithMessage("Brand not found.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100)
            .MustAsync(BeUniqueName)
            .WithMessage("A brand with this name already exists.");
    }

    private async Task<bool> BrandExists(
        int id,
        CancellationToken cancellationToken)
    {
        return await _context.Brands
            .AnyAsync(
                x => x.Id == id && !x.IsDeleted,
                cancellationToken);
    }

    private async Task<bool> BeUniqueName(
        UpdateBrandCommand request,
        string name,
        CancellationToken cancellationToken)
    {
        var normalizedName = name.Trim().ToLower();

        return !await _context.Brands.AnyAsync(
            x => x.Name.ToLower() == normalizedName
                 && x.Id != request.Id
                 && !x.IsDeleted,
            cancellationToken);
    }
}
