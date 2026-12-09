
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.Managements.Products.Dtos;

namespace OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductDetails
{
    public class GetProductDetailsHandler : IRequestHandler<GetProductDetailsQuery, ProductDetailsDto?>
    {
        private readonly IApplicationDbContext _context;
        public GetProductDetailsHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ProductDetailsDto?> Handle(
            GetProductDetailsQuery request,
            CancellationToken cancellationToken)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == request.productId)
                .Select(p => new ProductDetailsDto(
                    p.Id,
                    p.Name,
                    p.Description,
                    p.BrandId,
                    p.Brand.Name,

                    p.Categories
                        .Select(c => new ProductCategoryDetailsDto(
                            c.CategoryId,
                            c.Category.Name
                        ))
                        .ToList(),

                    p.Variants.Count(),
                    p.CreatedOn,
                    p.LastModifiedOn
                ))
                .SingleOrDefaultAsync(cancellationToken);

            return product;
        }
    }
}
