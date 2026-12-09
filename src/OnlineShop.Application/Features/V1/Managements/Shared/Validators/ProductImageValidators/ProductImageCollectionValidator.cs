using FluentValidation;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.Shared.Validators.ProductImageValidators;

public class ProductImageCollectionValidator
    : AbstractValidator<IReadOnlyCollection<ProductImageUploadDto>?>
{
    private const int MaxImagesPerProduct = 5;

    public ProductImageCollectionValidator(
        IValidator<ProductImageUploadDto> imageValidator)
    {
        RuleFor(images => images)
            .Must(images =>
                images is null || images.Count <= MaxImagesPerProduct)
            .WithMessage(
                $"A product cannot have more than {MaxImagesPerProduct} images.");

        RuleFor(images => images)
            .Must(images =>
                images is null ||
                images.Count(image => image.IsMain) <= 1)
            .WithMessage("Only one main image is allowed.");

        RuleFor(images => images)
            .Must(images =>
                images is null ||
                images.Select(image => image.DisplayOrder)
                    .Distinct()
                    .Count() == images.Count)
            .WithMessage("Image display orders must be unique.");

        RuleForEach(images =>
                images ?? Array.Empty<ProductImageUploadDto>())
            .SetValidator(imageValidator);
    }
}
