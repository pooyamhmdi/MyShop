using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Dtos.SpecificationValueDto;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.AddProductVariant.Validators;

public class AddProductVariantCommandValidator
    : AbstractValidator<AddProductVariantCommand>
{
    private readonly IApplicationDbContext _context;

    public AddProductVariantCommandValidator(
        IApplicationDbContext context,
        IValidator<IReadOnlyCollection<ProductImageUploadDto>?> imageCollectionValidator,
        IValidator<SpecificationValuesValidationDto> specificationValuesValidator)
    {
        _context = context;

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.SKU)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(100)
            .MustAsync(SkuIsUnique)
            .WithMessage("SKU already exists.");

        RuleFor(x => x.PurchasePrice)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Price)
            .GreaterThan(0);

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.SpecificationValues)
            .CustomAsync(async (values, context, cancellationToken) =>
            {
                var command = context.InstanceToValidate;

                var validationDto = new SpecificationValuesValidationDto(
                    command.ProductId,
                    values
                );

                var result = await specificationValuesValidator.ValidateAsync(
                    validationDto,
                    cancellationToken
                );

                foreach (var error in result.Errors)
                {
                    context.AddFailure(error.ErrorMessage);
                }
            });

        RuleFor(x => x.Images)
            .SetValidator(imageCollectionValidator);
    }

    private async Task<bool> SkuIsUnique(
        string sku,
        CancellationToken cancellationToken)
    {
        return !await _context.ProductVariants
            .IgnoreQueryFilters()
            .AnyAsync(
                variant => variant.SKU == sku,
                cancellationToken);
    }
}
