using OnlineShop.Application.Features.V1.Products.Managements.Dtos;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Common.Interfaces;

public interface IProductImageService
{
    Task<IReadOnlyList<ProductImage>> UploadAsync(
        IReadOnlyCollection<ProductImageUploadDto> images,
        CancellationToken cancellationToken);

    Task DeleteFilesAsync(
        IReadOnlyCollection<string> imageUrls,
        CancellationToken cancellationToken);
}