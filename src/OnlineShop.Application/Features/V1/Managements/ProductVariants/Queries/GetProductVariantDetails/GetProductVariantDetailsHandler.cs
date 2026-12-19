using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantDetails.Dtos;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantDetails;

public class GetProductVariantDetailsHandler
    : IRequestHandler<GetProductVariantDetailsQuery, ProductVariantDetailsDto?>
{
    private readonly IApplicationDbContext _context;

    public GetProductVariantDetailsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProductVariantDetailsDto?> Handle(
        GetProductVariantDetailsQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.ProductVariants
            .AsNoTracking()
            .Where(v => v.Id == request.VariantId)
            .Select(v => new ProductVariantDetailsDto(
                v.Id,
                v.Name,
                v.SKU,
                v.PurchasePrice,
                v.Price,
                v.Stock,
                v.ProductId,
                v.Product.Name,
                v.CreatedOn,
                v.LastModifiedOn
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }
}