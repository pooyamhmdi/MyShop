using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.UpdateBrand;

public record UpdateBrandCommand(
    int Id,
    string Name
) : IRequest<bool>;