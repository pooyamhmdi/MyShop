using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.AddVariantImages;

public class AddVariantImagesCommandHandler
    : IRequestHandler<AddVariantImagesCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly IImageStorage _imageStorage;
    private readonly ILogger<AddVariantImagesCommandHandler> _logger;

    public AddVariantImagesCommandHandler(
        IApplicationDbContext context,
        IImageStorage imageStorage,
        ILogger<AddVariantImagesCommandHandler> logger)
    {
        _context = context;
        _imageStorage = imageStorage;
        _logger = logger;
    }

    public async Task<bool> Handle(
        AddVariantImagesCommand request,
        CancellationToken cancellationToken)
    {
        var variantExists = await _context.ProductVariants
            .AnyAsync(
                variant => variant.Id == request.VariantId,
                cancellationToken);

        if (!variantExists)
            return false;

        var existingImages = await _context.ProductImages
            .Where(image => image.ProductVariantId == request.VariantId)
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

        var variantImages = new List<ProductImage>();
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
                        : variantImages.Count == 0;

                    if (isMain)
                        hasMainImage = true;
                }

                var displayOrder = image.DisplayOrder;

                if (!usedDisplayOrders.Add(displayOrder))
                {
                    displayOrder = usedDisplayOrders.Max() + 1;
                    usedDisplayOrders.Add(displayOrder);
                }

                variantImages.Add(new ProductImage
                {
                    ProductVariantId = request.VariantId,
                    ImageUrl = imageUrl,
                    IsMain = isMain,
                    DisplayOrder = displayOrder
                });
            }

            _context.ProductImages.AddRange(variantImages);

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
                catch (Exception cleanupException)
                {
                    _logger.LogWarning(
                        cleanupException,
                        "Failed to delete uploaded image {ImageUrl} after database save failure.",
                        imageUrl);
                }
            }

            throw;
        }
    }
}
