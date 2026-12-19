using FluentValidation;
using OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductImages;

namespace OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductImages.Validators;

public class GetProductImagesValidator
    : AbstractValidator<GetProductImagesQuery>
{
    public GetProductImagesValidator()
    {
        RuleFor(p => p.ProductId)
            .GreaterThan(0)
            .WithMessage("ProductId must be greater than 0.");
    }
}
