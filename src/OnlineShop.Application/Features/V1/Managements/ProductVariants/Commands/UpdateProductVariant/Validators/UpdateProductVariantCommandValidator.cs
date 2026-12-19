using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.UpdateProductVariant.Validators;

public class UpdateProductVariantCommandValidator
    : AbstractValidator<UpdateProductVariantCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductVariantCommandValidator(
        IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.VariantId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .MustAsync(VariantExists)
            .WithMessage("Product variant not found.")
            .DependentRules(() =>
            {
                RuleFor(x => x.Name)
                    .NotEmpty()
                    .MaximumLength(200);

                RuleFor(x => x.SKU)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty()
                    .MaximumLength(100)
                    .MustAsync(SkuIsUnique)
                    .WithMessage("SKU already exists.");

                RuleFor(x => x.PurchasePrice)
                    .GreaterThanOrEqualTo(0);

                RuleFor(x => x.Price)
                    .GreaterThan(0);

                RuleFor(x => x.Stock)
                    .GreaterThanOrEqualTo(0);
            });
    }

    private async Task<bool> VariantExists(
        long variantId,
        CancellationToken cancellationToken)
    {
        return await _context.ProductVariants
            .AnyAsync(
                x => x.Id == variantId,
                cancellationToken
            );
    }

    private async Task<bool> SkuIsUnique(
        UpdateProductVariantCommand command,
        string sku,
        CancellationToken cancellationToken)
    {
        return !await _context.ProductVariants
            .AnyAsync(
                variant =>
                    variant.Id != command.VariantId &&
                    variant.SKU == sku,
                cancellationToken
            );
    }
}