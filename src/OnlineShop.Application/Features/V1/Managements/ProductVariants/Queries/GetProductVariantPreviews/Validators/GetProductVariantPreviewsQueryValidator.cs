using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantPreviews.Validators;

public class GetProductVariantPreviewsQueryValidator
    : AbstractValidator<GetProductVariantPreviewsQuery>
{
    private readonly IApplicationDbContext _context;

    public GetProductVariantPreviewsQueryValidator(
        IApplicationDbContext context)
    {
        _context = context;

        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        When(x => x.Filter != null, () =>
        {
            RuleFor(x => x.Filter!.ProductId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .MustAsync(ProductExists)
                .WithMessage("Product not found.")
                .When(x => x.Filter?.ProductId.HasValue == true);

            RuleFor(x => x.Filter!.BrandId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .MustAsync(BrandExists)
                .WithMessage("Brand not found.")
                .When(x => x.Filter?.BrandId.HasValue == true);

            RuleFor(x => x.Filter!.CategoryId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .MustAsync(CategoryExists)
                .WithMessage("Category not found.")
                .When(x => x.Filter?.CategoryId.HasValue == true);
        });
    }

    private async Task<bool> ProductExists(
        long? productId,
        CancellationToken cancellationToken)
    {
        return await _context.Products
            .AnyAsync(x => x.Id == productId, cancellationToken);
    }

    private async Task<bool> BrandExists(
        long? brandId,
        CancellationToken cancellationToken)
    {
        return await _context.Brands
            .AnyAsync(x => x.Id == brandId, cancellationToken);
    }

    private async Task<bool> CategoryExists(
        long? categoryId,
        CancellationToken cancellationToken)
    {
        return await _context.Categories
            .AnyAsync(x => x.Id == categoryId, cancellationToken);
    }
}