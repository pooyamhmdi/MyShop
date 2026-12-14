
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.AddProductImages;

public class AddProductImagesCommandHandler
    : IRequestHandler<AddProductImagesCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly IImageStorage _imageStorage;

    public AddProductImagesCommandHandler(
        IApplicationDbContext context,
        IImageStorage imageStorage)
    {
        _context = context;
        _imageStorage = imageStorage;
    }

    public async Task<bool> Handle(
        AddProductImagesCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .SingleOrDefaultAsync(
                p => p.Id == request.ProductId,
                cancellationToken);

        if (product is null)
            return false;

        var existingImages = await _context.ProductImages
            .Where(image => image.ProductId == request.ProductId)
            .Select(image => new
            {
                image.IsMain,
                image.DisplayOrder
            })
            .ToListAsync(cancellationToken);

        var hasMainImage = existingImages.Any(image => image.IsMain);

        var requestedMainImage = request.Images
            .FirstOrDefault(image => image.IsMain);

        var usedDisplayOrders = existingImages
            .Select(image => image.DisplayOrder)
            .ToHashSet();

        var productImages = new List<ProductImage>();
        var savedImageUrls = new List<string>();

        try
        {
            foreach (var image in request.Images)
            {
                var imageUrl = await _imageStorage.SaveAsync(
                    image.Content,
                    image.FileName,
                    image.ContentType,
                    cancellationToken);

                savedImageUrls.Add(imageUrl);

                var isMain = false;

                if (!hasMainImage)
                {
                    isMain = requestedMainImage is not null
                        ? image == requestedMainImage
                        : productImages.Count == 0;

                    if (isMain)
                        hasMainImage = true;
                }

                var displayOrder = image.DisplayOrder;

                if (usedDisplayOrders.Contains(displayOrder))
                {
                    displayOrder = usedDisplayOrders.Count == 0
                        ? 0
                        : usedDisplayOrders.Max() + 1;
                }

                usedDisplayOrders.Add(displayOrder);

                var productImage = new ProductImage
                {
                    ProductId = request.ProductId,
                    ImageUrl = imageUrl,
                    IsMain = isMain,
                    DisplayOrder = displayOrder
                };

                productImages.Add(productImage);
            }

            _context.ProductImages.AddRange(productImages);

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
        catch
        {
            foreach (var imageUrl in savedImageUrls)
            {
                try
                {
                    await _imageStorage.DeleteAsync(
                        imageUrl,
                        CancellationToken.None);
                }
                catch
                {
                    // Ignore cleanup errors to preserve the original exception.
                }
            }

            throw;
        }
    }
}
