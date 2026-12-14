using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.DeleteProductImage.Validators;

public class DeleteProductImageCommandValidator
    : AbstractValidator<DeleteProductImageCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteProductImageCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.ProductId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .WithMessage("Product ID must be greater than zero.")
            .MustAsync(ProductExists)
            .WithMessage("The product was not found!")
            .DependentRules(() =>
            {
                RuleFor(x => x.ImageId)
                    .Cascade(CascadeMode.Stop)
                    .GreaterThan(0)
                    .WithMessage("Image ID must be greater than zero.")
                    .MustAsync((command, imageId, cancellationToken) =>
                        ImageBelongsToProduct(
                            command.ProductId,
                            imageId,
                            cancellationToken))
                    .WithMessage("The image does not belong to this product!");
            });
    }

    private async Task<bool> ProductExists(
        long productId,
        CancellationToken cancellationToken)
    {
        return await _context.Products.AnyAsync(
            p => p.Id == productId,
            cancellationToken);
    }

    private async Task<bool> ImageBelongsToProduct(
        long productId,
        long imageId,
        CancellationToken cancellationToken)
    {
        return await _context.ProductImages.AnyAsync(
            image => image.Id == imageId
                && image.ProductId == productId,
            cancellationToken);
    }
}
