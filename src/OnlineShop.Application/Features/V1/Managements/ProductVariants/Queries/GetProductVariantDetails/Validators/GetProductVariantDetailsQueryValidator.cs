using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantDetails.Validators;

public class GetProductVariantDetailsQueryValidator
    : AbstractValidator<GetProductVariantDetailsQuery>
{
    private readonly IApplicationDbContext _context;

    public GetProductVariantDetailsQueryValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.VariantId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .MustAsync(VariantExists)
            .WithMessage("Product variant not found.");
    }

    private async Task<bool> VariantExists(
        long variantId,
        CancellationToken cancellationToken)
    {
        return await _context.ProductVariants
            .AnyAsync(v => v.Id == variantId, cancellationToken);
    }
}