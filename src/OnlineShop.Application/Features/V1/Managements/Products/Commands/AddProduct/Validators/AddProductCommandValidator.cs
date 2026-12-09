using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.Products.Commands.AddProduct.Validators;

public class AddProductCommandValidator : AbstractValidator<AddProductCommand>
{
    private readonly IApplicationDbContext _context;

    public AddProductCommandValidator(
        IApplicationDbContext context,
        IValidator<IReadOnlyCollection<ProductImageUploadDto>?> imageCollectionValidator)
    {
        _context = context;

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(4000);

        RuleFor(x => x.BrandId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .MustAsync(BrandExists)
            .WithMessage("Brand was not found.");

        RuleFor(x => x.CategoryIds)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Duplicate category IDs are not allowed.")
            .MustAsync(CategoriesExist)
            .WithMessage("One or more categories were not found.");

        RuleForEach(x => x.CategoryIds)
            .GreaterThan(0);

        RuleFor(x => x.Images)
            .SetValidator(imageCollectionValidator);
    }

    private async Task<bool> BrandExists(
        long brandId,
        CancellationToken cancellationToken)
    {
        return await _context.Brands
            .AnyAsync(b => b.Id == brandId, cancellationToken);
    }

    private async Task<bool> CategoriesExist(
        IReadOnlyCollection<long> categoryIds,
        CancellationToken cancellationToken)
    {
        var existingCount = await _context.Categories
            .CountAsync(
                c => categoryIds.Contains(c.Id),
                cancellationToken);

        return existingCount == categoryIds.Count;
    }
}
