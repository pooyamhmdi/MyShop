using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Queries.GetProductVariantImages;

public class GetProductVariantImagesHandler
    : IRequestHandler<GetProductVariantImagesQuery, IReadOnlyCollection<ProductImageDetailsDto>?>
{
    private readonly IApplicationDbContext _context;

    public GetProductVariantImagesHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<ProductImageDetailsDto>?> Handle(
        GetProductVariantImagesQuery request,
        CancellationToken cancellationToken)
    {
        var variant = await _context.ProductVariants
            .AsNoTracking()
            .Where(v => v.Id == request.VariantId)
            .Select(v => new
            {
                Images = v.Images
                    .OrderByDescending(i => i.IsMain)
                    .ThenBy(i => i.DisplayOrder)
                    .ThenBy(i => i.Id)
                    .Select(i => new ProductImageDetailsDto(
                        i.Id,
                        i.ImageUrl,
                        i.IsMain,
                        i.DisplayOrder
                    ))
                    .ToList()
            })
            .SingleOrDefaultAsync(cancellationToken);

        return variant?.Images;
    }
}