
using Microsoft.Extensions.Logging;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Common.Services;

public class ProductImageService : IProductImageService
{
    private readonly IImageStorage _imageStorage;
    private readonly ILogger<ProductImageService> _logger;

    public ProductImageService(
        IImageStorage imageStorage,
        ILogger<ProductImageService> logger)
    {
        _imageStorage = imageStorage;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ProductImage>> UploadAsync(
        IReadOnlyCollection<ProductImageUploadDto> images,
        CancellationToken cancellationToken)
    {
        var productImages = new List<ProductImage>();
        var uploadedImageUrls = new List<string>();

        try
        {
            foreach (var image in images)
            {
                var imageUrl = await _imageStorage.SaveAsync(
                    image.Content,
                    image.FileName,
                    image.ContentType,
                    cancellationToken);

                uploadedImageUrls.Add(imageUrl);

                var productImage = new ProductImage
                {
                    ImageUrl = imageUrl,
                    IsMain = image.IsMain,
                    DisplayOrder = image.DisplayOrder
                };

                productImages.Add(productImage);
            }

            return productImages;
        }
        catch
        {
            await CleanupUploadedImagesAsync(uploadedImageUrls);
            throw;
        }
    }

    public async Task DeleteFilesAsync(
        IReadOnlyCollection<string> imageUrls,
        CancellationToken cancellationToken)
    {
        foreach (var imageUrl in imageUrls)
        {
            await _imageStorage.DeleteAsync(
                imageUrl,
                cancellationToken);
        }
    }

    private async Task CleanupUploadedImagesAsync(
        IReadOnlyCollection<string> imageUrls)
    {
        foreach (var imageUrl in imageUrls)
        {
            try
            {
                await _imageStorage.DeleteAsync(
                    imageUrl,
                    CancellationToken.None);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Failed to clean up uploaded image {ImageUrl}.",
                    imageUrl);
            }
        }
    }
}
