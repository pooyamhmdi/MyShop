using MediatR;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Features.V1.Managements.Products.Commands.AddProduct;

public class AddProductCommandHandler
    : IRequestHandler<AddProductCommand, long>
{
    private readonly IApplicationDbContext _context;

    public AddProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<long> Handle(
        AddProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            BrandId = request.BrandId,
            Categories = request.CategoryIds
                .Select(categoryId => new ProductCategory
                {
                    CategoryId = categoryId
                })
                .ToList()
        };

        await _context.Products.AddAsync(
            product,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
