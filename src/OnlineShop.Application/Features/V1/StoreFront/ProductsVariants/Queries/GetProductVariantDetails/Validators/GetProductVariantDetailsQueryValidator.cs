using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Queries.GetProductVariantDetails.Validators;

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
            .WithMessage("Variant ID must be greater than zero.")
            .MustAsync(VariantExists)
            .WithMessage("Variant not found.");
    }
    private async Task<bool> VariantExists(
    long variantId,
    CancellationToken cancellationToken)
    {
        return await _context.ProductVariants
            .AnyAsync(x => x.Id == variantId, cancellationToken);
    }
}