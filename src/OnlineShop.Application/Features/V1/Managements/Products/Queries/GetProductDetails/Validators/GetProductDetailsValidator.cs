using FluentValidation;
using OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductDetails;

namespace OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductDetails.Validators;

public class GetProductDetailsValidator
    : AbstractValidator<GetProductDetailsQuery>
{
    public GetProductDetailsValidator()
    {
        RuleFor(p => p.productId)
            .GreaterThan(0)
            .WithMessage("ProductId must be greater than 0.");
    }
}
