using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.DeleteBrand;

public record DeleteBrandCommand(long Id) : IRequest<bool>;