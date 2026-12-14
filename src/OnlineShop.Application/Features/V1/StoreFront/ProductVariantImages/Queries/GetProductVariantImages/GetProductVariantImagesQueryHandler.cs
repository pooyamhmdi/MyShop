using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariantImages.Queries.GetProductVariantImages.Dtos;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductVariantImages.Queries.GetProductVariantImages
{
    public class GetProductVariantImagesQueryHandler
    : IRequestHandler<GetProductVariantImagesQuery, IReadOnlyList<ProductVariantImageDto>>
    {
        private readonly IApplicationDbContext _context;
        public GetProductVariantImagesQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ProductVariantImageDto>> Handle(GetProductVariantImagesQuery request, CancellationToken cancellationToken)
        {
            var productVariant = await _context.ProductVariants
            .AsNoTracking()
            .SingleOrDefaultAsync(p => p.Id == request.VariantId, cancellationToken);
            if (productVariant is null)
                throw new KeyNotFoundException("Product variant not found.");

            var images = await _context.ProductImages
                .AsNoTracking()
                .Where(x => x.ProductVariantId == request.VariantId)
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync(cancellationToken);

            if (images.Any())
            {
                return images.Select(i => new ProductVariantImageDto(
                    i.ImageUrl,
                    i.IsMain,
                    i.DisplayOrder
                )).ToList();
            }
            var productImages = await _context.ProductImages
                .AsNoTracking()
                .Where(x => x.ProductId == productVariant.ProductId)
                .OrderBy(x => x.DisplayOrder)
                .Select(i => new ProductVariantImageDto(
                    i.ImageUrl,
                    i.IsMain,
                    i.DisplayOrder
                ))
                .ToListAsync(cancellationToken);

            return productImages;
        }
    }
}