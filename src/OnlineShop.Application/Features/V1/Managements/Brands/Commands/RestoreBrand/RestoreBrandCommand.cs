using MediatR;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Commands.RestoreBrand;

public record RestoreBrandCommand(long Id) : IRequest<bool>;