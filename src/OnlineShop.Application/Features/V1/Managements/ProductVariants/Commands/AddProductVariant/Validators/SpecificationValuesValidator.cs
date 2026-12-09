using System.Globalization;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Dtos.SpecificationValueDto;
using OnlineShop.Domain.Entities.specification;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.AddProductVariant.Validators;

public class SpecificationValuesValidator
    : AbstractValidator<SpecificationValuesValidationDto>
{
    private readonly IApplicationDbContext _context;

    public SpecificationValuesValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.ProductId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .MustAsync(ProductExists)
            .WithMessage("Product was not found.")
            .DependentRules(() =>
            {
                RuleFor(x => x.Values)
                    .Cascade(CascadeMode.Stop)
                    .NotNull()
                    .Must(values =>
                        values.Select(x => x.SpecificationId)
                            .Distinct()
                            .Count() == values.Count)
                    .WithMessage("Duplicate specifications are not allowed.")
                    .CustomAsync(ValidateValues);
            });
    }

    private async Task<bool> ProductExists(
        long productId,
        CancellationToken cancellationToken)
    {
        return await _context.Products
            .AnyAsync(
                product => product.Id == productId,
                cancellationToken);
    }

    private async Task ValidateValues(
        IReadOnlyCollection<SpecificationValueInputDto> values,
        ValidationContext<SpecificationValuesValidationDto> context,
        CancellationToken cancellationToken)
    {
        if (values.Count == 0)
            return;

        var productId = context.InstanceToValidate.ProductId;

        // Get product categories.
        var productCategoryIds = await _context.ProductCategories
            .AsNoTracking()
            .Where(x => x.ProductId == productId)
            .Select(x => x.CategoryId)
            .ToHashSetAsync(cancellationToken);

        // Get requested specifications.
        var specificationIds = values
            .Select(x => x.SpecificationId)
            .Distinct()
            .ToArray();

        var specifications = await _context.Specifications
            .AsNoTracking()
            .Where(x => specificationIds.Contains(x.Id))
            .Select(x => new
            {
                x.Id,
                x.Type,
                x.CategoryId
            })
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        // Get requested options.
        var optionIds = values
            .Where(x => x.SpecificationOptionId.HasValue &&
                        x.SpecificationOptionId.Value > 0)
            .Select(x => x.SpecificationOptionId!.Value)
            .Distinct()
            .ToArray();

        var options = await _context.SpecificationOptions
            .AsNoTracking()
            .Where(x => optionIds.Contains(x.Id))
            .Select(x => new
            {
                x.Id,
                x.SpecificationId
            })
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var index = 0;

        foreach (var value in values)
        {
            var propertyPath = $"{nameof(context.InstanceToValidate.Values)}[{index}]";

            if (!specifications.TryGetValue(
                    value.SpecificationId,
                    out var specification))
            {
                context.AddFailure(
                    $"{propertyPath}.SpecificationId",
                    "Specification was not found.");

                index++;
                continue;
            }

            // Specification must belong to a product category.
            if (!productCategoryIds.Contains(specification.CategoryId))
            {
                context.AddFailure(
                    $"{propertyPath}.SpecificationId",
                    "Specification does not belong to the product categories.");

                index++;
                continue;
            }

            switch (specification.Type)
            {
                case SpecificationType.Select:

                    if (!value.SpecificationOptionId.HasValue ||
                        value.SpecificationOptionId.Value <= 0)
                    {
                        context.AddFailure(
                            $"{propertyPath}.SpecificationOptionId",
                            "An option must be selected.");
                    }
                    else if (!options.TryGetValue(
                                 value.SpecificationOptionId.Value,
                                 out var option))
                    {
                        context.AddFailure(
                            $"{propertyPath}.SpecificationOptionId",
                            "Specification option was not found.");
                    }
                    else if (option.SpecificationId != specification.Id)
                    {
                        context.AddFailure(
                            $"{propertyPath}.SpecificationOptionId",
                            "Selected option does not belong to this specification.");
                    }

                    if (!string.IsNullOrWhiteSpace(value.Value))
                    {
                        context.AddFailure(
                            $"{propertyPath}.Value",
                            "Select specifications cannot have a direct value.");
                    }

                    break;

                case SpecificationType.Text:
                case SpecificationType.Number:
                case SpecificationType.Boolean:

                    if (value.SpecificationOptionId.HasValue)
                    {
                        context.AddFailure(
                            $"{propertyPath}.SpecificationOptionId",
                            "This specification does not accept an option.");
                    }

                    if (string.IsNullOrWhiteSpace(value.Value))
                    {
                        context.AddFailure(
                            $"{propertyPath}.Value",
                            "A value is required.");

                        break;
                    }

                    if (value.Value.Length > 1000)
                    {
                        context.AddFailure(
                            $"{propertyPath}.Value",
                            "Value cannot exceed 1000 characters.");

                        break;
                    }

                    if (specification.Type == SpecificationType.Number &&
                        !decimal.TryParse(
                            value.Value,
                            NumberStyles.Number,
                            CultureInfo.InvariantCulture,
                            out _))
                    {
                        context.AddFailure(
                            $"{propertyPath}.Value",
                            "A valid numeric value is required.");
                    }

                    if (specification.Type == SpecificationType.Boolean &&
                        !bool.TryParse(value.Value, out _))
                    {
                        context.AddFailure(
                            $"{propertyPath}.Value",
                            "A valid Boolean value is required.");
                    }

                    break;

                default:

                    context.AddFailure(
                        $"{propertyPath}.SpecificationId",
                        "Unsupported specification type.");

                    break;
            }

            index++;
        }
    }
}
