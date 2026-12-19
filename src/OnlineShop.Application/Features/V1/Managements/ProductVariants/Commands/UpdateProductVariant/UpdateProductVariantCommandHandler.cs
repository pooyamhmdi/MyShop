using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.UpdateProductVariant;

public class UpdateProductVariantCommandHandler
    : IRequestHandler<UpdateProductVariantCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateProductVariantCommandHandler(
        IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        UpdateProductVariantCommand request,
        CancellationToken cancellationToken)
    {
        var productVariant = await _context.ProductVariants
            .FirstOrDefaultAsync(
                x => x.Id == request.VariantId,
                cancellationToken);

        if (productVariant is null)
        {
            throw new KeyNotFoundException("Product variant not found.");
        }

        productVariant.Name = request.Name.Trim();
        productVariant.SKU = request.SKU.Trim();
        productVariant.PurchasePrice = request.PurchasePrice;
        productVariant.Price = request.Price;
        productVariant.Stock = request.Stock;

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}