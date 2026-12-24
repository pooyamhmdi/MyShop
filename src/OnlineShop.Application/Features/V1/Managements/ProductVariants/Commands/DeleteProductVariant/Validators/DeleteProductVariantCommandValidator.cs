using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.DeleteProductVariant.Validators;

public class DeleteProductVariantCommandValidator
    : AbstractValidator<DeleteProductVariantCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductVariantCommandValidator(IApplicationDbContext context)
    {
        _context = context;
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.variantId)
            .GreaterThan(0)
            .WithMessage("Variant ID must be greater than zero.");

        RuleFor(x => x.variantId)
            .MustAsync(VariantExists)
            .WithMessage("Product variant was not found.");
    }

    private async Task<bool> VariantExists(
        long variantId,
        CancellationToken cancellationToken)
    {
        return await _context.ProductVariants
            .AnyAsync(x => x.Id == variantId, cancellationToken);
    }
}