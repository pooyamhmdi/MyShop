using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.Products.Commands.UpdateProduct.Validators;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.ProductId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .MustAsync(ProductExists)
            .WithMessage("Product not found.");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .MaximumLength(200)
            .WithMessage("Product name cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Product description is required.")
            .MaximumLength(4000)
            .WithMessage("Product description cannot exceed 4000 characters.");

        RuleFor(x => x.BrandId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .MustAsync(BrandExists)
            .WithMessage("Brand not found.");

        RuleFor(x => x.CategoryIds)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Duplicate category IDs are not allowed.")
            .MustAsync(CategoriesExist)
            .WithMessage("One or more categories do not exist.");

        RuleForEach(x => x.CategoryIds)
            .GreaterThan(0)
            .WithMessage("Category ID must be greater than zero.");
    }

    private async Task<bool> ProductExists(long productId, CancellationToken cancellationToken)
    {
        return await _context.Products
            .AnyAsync(p => p.Id == productId, cancellationToken);
    }

    private async Task<bool> BrandExists(
        long brandId,
        CancellationToken cancellationToken)
    {
        return await _context.Brands
            .AnyAsync(
                b => b.Id == brandId && !b.IsDeleted,
                cancellationToken);
    }

    private async Task<bool> CategoriesExist(
        IReadOnlyCollection<long> categoryIds,
        CancellationToken cancellationToken)
    {
        var count = await _context.Categories
            .CountAsync(c => categoryIds.Contains(c.Id), cancellationToken);

        return count == categoryIds.Count;
    }
}