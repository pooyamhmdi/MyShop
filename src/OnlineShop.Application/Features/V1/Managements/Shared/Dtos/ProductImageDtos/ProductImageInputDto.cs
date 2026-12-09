namespace OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos
{
    public record ProductImageInputDto(
        string ImageUrl,
        bool IsMain,
        int DisplayOrder
    );
}
