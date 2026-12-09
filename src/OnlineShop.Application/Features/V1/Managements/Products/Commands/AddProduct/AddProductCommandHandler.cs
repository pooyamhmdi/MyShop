using MediatR;
using Microsoft.Extensions.Logging;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Features.V1.Managements.Products.Commands.AddProduct;

public class AddProductCommandHandler
    : IRequestHandler<AddProductCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly IProductImageService _productImageService;
    private readonly ILogger<AddProductCommandHandler> _logger;

    public AddProductCommandHandler(
        IApplicationDbContext context,
        IProductImageService productImageService,
        ILogger<AddProductCommandHandler> logger)
    {
        _context = context;
        _productImageService = productImageService;
        _logger = logger;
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

        IReadOnlyList<ProductImage> uploadedImages =
            Array.Empty<ProductImage>();

        try
        {
            if (request.Images is { Count: > 0 })
            {
                uploadedImages = await _productImageService.UploadAsync(
                    request.Images,
                    cancellationToken);

                foreach (var image in uploadedImages)
                {
                    product.Images.Add(image);
                }
            }

            await _context.Products.AddAsync(
                product,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return product.Id;
        }
        catch
        {
            foreach (var image in uploadedImages)
            {
                try
                {
                    await _productImageService.DeleteFilesAsync(
                        new[] { image.ImageUrl },
                        CancellationToken.None);
                }
                catch (Exception cleanupException)
                {
                    _logger.LogError(
                        cleanupException,
                        "Failed to clean up image {ImageUrl}.",
                        image.ImageUrl);
                }
            }

            throw;
        }
    }
}
