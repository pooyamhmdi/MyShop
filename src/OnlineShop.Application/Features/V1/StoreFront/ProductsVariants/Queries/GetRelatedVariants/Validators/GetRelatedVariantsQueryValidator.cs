using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedVariants.Validators;

public class GetRelatedVariantsQueryValidator
    : AbstractValidator<GetRelatedVariantsQuery>
{
    private readonly IApplicationDbContext _context;

    public GetRelatedVariantsQueryValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.VariantId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .WithMessage("Variant ID must be greater than zero.")
            .MustAsync(VariantExists)
            .WithMessage("Product variant not found.");
    }

    private async Task<bool> VariantExists(
        long variantId,
        CancellationToken cancellationToken)
    {
        return await _context.ProductVariants
            .AnyAsync(x => x.Id == variantId, cancellationToken);
    }
}
