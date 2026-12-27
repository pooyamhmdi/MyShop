using FluentValidation;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrands.Validators;

public class GetBrandsQueryValidator : AbstractValidator<GetBrandsQuery>
{
    public GetBrandsQueryValidator()
    {
        RuleFor(x => x.SearchTerm)
            .MaximumLength(100);

        RuleFor(x => x.Id)
            .GreaterThan(0)
            .When(x => x.Id.HasValue);

        RuleFor(x => x.SortBy)
            .IsInEnum()
            .When(x => x.SortBy.HasValue);
    }
}