
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.DeleteVariantImage.Validators;

public class DeleteVariantImageCommandValidator
    : AbstractValidator<DeleteVariantImageCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteVariantImageCommandValidator(
        IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.VariantId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .MustAsync(VariantExists)
            .WithMessage("Product variant does not exist.")
            .DependentRules(() =>
            {
                RuleFor(x => x.ImageId)
                    .Cascade(CascadeMode.Stop)
                    .GreaterThan(0)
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
        DeleteVariantImageCommand command,
        long imageId,
        CancellationToken cancellationToken)
    {
        return await _context.ProductImages
            .AnyAsync(
                image => image.Id == imageId
                    && image.ProductVariantId == command.VariantId,
                cancellationToken);
    }
}
