using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.AddBrand
{
    public record AddBrandCommand(string Name)
    : IRequest<bool>;
}