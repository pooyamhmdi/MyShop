
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedVariants.Dtos;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedVariants;

public class GetRelatedVariantsQueryHandler
    : IRequestHandler<GetRelatedVariantsQuery, IReadOnlyList<RelatedVariantDto>>
{
    private readonly IApplicationDbContext _context;

    public GetRelatedVariantsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<RelatedVariantDto>> Handle(
        GetRelatedVariantsQuery request,
        CancellationToken cancellationToken)
    {
        var currentVariant = await _context.ProductVariants
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.Id == request.VariantId,
                cancellationToken);

        if (currentVariant is null)
            throw new KeyNotFoundException("Product variant not found.");

        var relatedVariants = await _context.ProductVariants
            .AsNoTracking()
            .Where(x =>
                x.ProductId == currentVariant.ProductId &&
                x.Id != currentVariant.Id)
            .OrderBy(x => x.Id)
            .Select(x => new RelatedVariantDto(
                x.Id,
                x.Name,
                x.Price,
                x.Images
                    .Where(i => i.IsMain)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()
            ))
            .ToListAsync(cancellationToken);

        return relatedVariants;
    }
}
