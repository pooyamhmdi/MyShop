using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.AddProductImages;

public class AddProductImagesCommandValidator
    : AbstractValidator<AddProductImagesCommand>
{
    private readonly IApplicationDbContext _context;

    public AddProductImagesCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .MustAsync(ProductExists)
            .WithMessage("Product does not exist.");

        RuleFor(x => x.Images)
            .NotNull()
            .NotEmpty()
            .WithMessage("At least one image is required.");

        RuleFor(x => x.Images)
            .Must(images => images.Count(image => image.IsMain) <= 1)
            .When(x => x.Images is not null)
            .WithMessage("Only one image can be selected as the main image.");

        RuleForEach(x => x.Images)
            .ChildRules(image =>
            {
                image.RuleFor(x => x.DisplayOrder)
                    .GreaterThanOrEqualTo(0);
            })
            .When(x => x.Images is not null);
    }

    private async Task<bool> ProductExists(
        long productId,
        CancellationToken cancellationToken)
    {
        return await _context.Products.AnyAsync(
            p => p.Id == productId,
            cancellationToken);
    }
}