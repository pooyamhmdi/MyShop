using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Features.V1.Managements.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        public UpdateProductCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _context.Products
            .SingleOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);
            if (product is null)
                return false;

            product.Name = request.Name.Trim();
            product.Description = request.Description.Trim();
            product.BrandId = request.BrandId;

            var productCategories = await _context.ProductCategories
            .Where(p => p.ProductId == request.ProductId)
            .ToListAsync(cancellationToken);

            _context.ProductCategories.RemoveRange(productCategories);


            await _context.ProductCategories.AddRangeAsync(
                request.CategoryIds.Select(c => new ProductCategory
                {
                    CategoryId = c,
                    ProductId = request.ProductId
                }),
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}