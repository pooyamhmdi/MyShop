
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.AddVariantImages.Validators;

public class AddVariantImagesCommandValidator
    : AbstractValidator<AddVariantImagesCommand>
{
    private readonly IApplicationDbContext _context;

    public AddVariantImagesCommandValidator(
        IApplicationDbContext context)
    {
        _context = context;

        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.VariantId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .MustAsync(VariantExists)
            .WithMessage("Product variant does not exist.");

        RuleFor(x => x.Images)
            .NotNull()
            .NotEmpty()
            .WithMessage("At least one image is required.");

        When(x => x.Images is not null, () =>
        {
            RuleFor(x => x.Images)
                .Must(images => images.Count(image => image.IsMain) <= 1)
                .WithMessage("Only one image can be selected as the main image.");

            RuleForEach(x => x.Images)
                .ChildRules(image =>
                {
                    image.RuleFor(x => x.DisplayOrder)
                        .GreaterThanOrEqualTo(0);
                });
        });
    }

    private async Task<bool> VariantExists(
        long variantId,
        CancellationToken cancellationToken)
    {
        return await _context.ProductVariants.AnyAsync(
            v => v.Id == variantId,
            cancellationToken);
    }
}
