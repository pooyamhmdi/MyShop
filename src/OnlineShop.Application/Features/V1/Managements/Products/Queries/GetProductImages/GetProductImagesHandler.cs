using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.Managements.Products.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductImages;

public class GetProductImagesHandler
    : IRequestHandler<GetProductImagesQuery, IReadOnlyCollection<ProductImageDetailsDto>?>
{
    private readonly IApplicationDbContext _context;

    public GetProductImagesHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<ProductImageDetailsDto>?> Handle(
        GetProductImagesQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Where(p => p.Id == request.ProductId)
            .Select(p => new
            {
                Images = p.Images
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

        return product?.Images;
    }
}
