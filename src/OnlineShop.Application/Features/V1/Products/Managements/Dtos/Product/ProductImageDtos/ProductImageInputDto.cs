namespace OnlineShop.Application.Features.V1.Products.Managements.Dtos
{
    public record ProductImageInputDto(
        string ImageUrl,
        bool IsMain,
        int DisplayOrder
    );
}