using FluentValidation;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.RestoreBrand.Validators;

public class RestoreBrandCommandValidator : AbstractValidator<RestoreBrandCommand>
{
    public RestoreBrandCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Brand ID must be greater than zero.");
    }
}