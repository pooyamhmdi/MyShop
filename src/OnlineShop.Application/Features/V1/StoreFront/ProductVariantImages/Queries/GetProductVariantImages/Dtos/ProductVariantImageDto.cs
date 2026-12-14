
namespace OnlineShop.Application.Features.V1.StoreFront.ProductVariantImages.Queries.GetProductVariantImages.Dtos
{
    public record ProductVariantImageDto(
        string ImageUrl,
        bool IsMain,
        int DisplayOrder
    );
}