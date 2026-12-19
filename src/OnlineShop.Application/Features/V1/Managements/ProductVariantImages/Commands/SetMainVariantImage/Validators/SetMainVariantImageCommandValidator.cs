
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.SetMainVariantImage.Validators;

public class SetMainVariantImageCommandValidator
    : AbstractValidator<SetMainVariantImageCommand>
{
    private readonly IApplicationDbContext _context;

    public SetMainVariantImageCommandValidator(
        IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.VariantId)
            .GreaterThan(0)
            .MustAsync(VariantExists)
            .WithMessage("Product variant does not exist.");

        RuleFor(x => x.ImageId)
            .GreaterThan(0)
            .DependentRules(() =>
            {
                RuleFor(x => x)
                    .MustAsync(ImageBelongsToVariant)
                    .WithMessage("Image does not belong to this product variant.");
            });
    }

    private async Task<bool> VariantExists(
        long variantId,
        CancellationToken cancellationToken)
    {
        return await _context.ProductVariants
            .AnyAsync(
                variant => variant.Id == variantId,
                cancellationToken);
    }

    private async Task<bool> ImageBelongsToVariant(
        SetMainVariantImageCommand command,
        CancellationToken cancellationToken)
    {
        return await _context.ProductImages
            .AnyAsync(
                image => image.Id == command.ImageId
                    && image.ProductVariantId == command.VariantId,
                cancellationToken);
    }
}
