using MediatR;
using OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrandDetails.Dtos;

namespace OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrandDetails;

public record GetBrandDetailsQuery(long Id)
    : IRequest<BrandDetailsDto>;