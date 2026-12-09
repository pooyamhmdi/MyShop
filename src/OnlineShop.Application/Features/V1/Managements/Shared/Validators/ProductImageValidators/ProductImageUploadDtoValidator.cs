using FluentValidation;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.Shared.Validators.ProductImageValidators;

public class ProductImageUploadDtoValidator
    : AbstractValidator<ProductImageUploadDto>
{
    private const long MaxImageSizeBytes = 5L * 1024 * 1024;

    public ProductImageUploadDtoValidator()
    {
        RuleFor(x => x.Content)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Image content is required.")
            .Must(content => content.CanRead)
            .WithMessage("Image content must be readable.");

        RuleFor(x => x.FileName)
            .NotEmpty()
            .WithMessage("Image file name is required.");

        RuleFor(x => x.ContentType)
            .NotEmpty()
            .WithMessage("Image content type is required.");

        RuleFor(x => x.Length)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .WithMessage("Image file cannot be empty.")
            .LessThanOrEqualTo(MaxImageSizeBytes)
            .WithMessage("Each image cannot exceed 5 MB.");

        RuleFor(x => x.DisplayOrder)
            .GreaterThan(0)
            .WithMessage("Image display order must be greater than zero.");

        RuleFor(x => x)
            .Must(HasSupportedImageFormat)
            .WithMessage("Only JPG, JPEG, PNG and WEBP images are allowed.")
            .When(x =>
                !string.IsNullOrWhiteSpace(x.FileName) &&
                !string.IsNullOrWhiteSpace(x.ContentType));
    }

    private static bool HasSupportedImageFormat(
        ProductImageUploadDto image)
    {
        var extension = Path.GetExtension(image.FileName)
            .ToLowerInvariant();

        if (extension == ".jpg" || extension == ".jpeg")
        {
            return string.Equals(
                image.ContentType,
                "image/jpeg",
                StringComparison.OrdinalIgnoreCase);
        }

        if (extension == ".png")
        {
            return string.Equals(
                image.ContentType,
                "image/png",
                StringComparison.OrdinalIgnoreCase);
        }

        if (extension == ".webp")
        {
            return string.Equals(
                image.ContentType,
                "image/webp",
                StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }
}
