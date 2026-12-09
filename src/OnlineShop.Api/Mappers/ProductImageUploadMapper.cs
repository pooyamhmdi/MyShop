using OnlineShop.Api.Controllers.Requests;
using OnlineShop.Api.Controllers.Requests.Shared;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

namespace OnlineShop.Api.Mappers;

public static class ProductImageUploadMapper
{
    public static IReadOnlyList<ProductImageUploadDto> Map(
        IReadOnlyCollection<AddProductImageRequest> images)
    {
        var result = new List<ProductImageUploadDto>(images.Count);

        try
        {
            foreach (var image in images)
            {
                var stream = image.File.OpenReadStream();

                result.Add(new ProductImageUploadDto(
                    stream,
                    image.File.FileName,
                    image.File.ContentType,
                    image.File.Length,
                    image.IsMain,
                    image.DisplayOrder
                ));
            }

            return result;
        }
        catch
        {
            foreach (var image in result)
            {
                image.Content.Dispose();
            }

            throw;
        }
    }
}
