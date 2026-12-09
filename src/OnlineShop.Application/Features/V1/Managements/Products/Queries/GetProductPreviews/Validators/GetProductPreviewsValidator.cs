using FluentValidation;
using OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductPreviews;

namespace OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductPreviews.Validators;

public class GetProductPreviewsValidator
    : AbstractValidator<GetProductPreviewsQuery>
{
    public GetProductPreviewsValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        When(x => x.Filter is not null, () =>
        {
            RuleFor(x => x.Filter!.SearchTerm)
                .MaximumLength(100);

            RuleFor(x => x.Filter!.BrandId)
                .GreaterThan(0);

            RuleFor(x => x.Filter!.CategoryId)
                .GreaterThan(0);

            RuleFor(x => x.Filter!.SortBy)
                .IsInEnum();
        });
    }
}
