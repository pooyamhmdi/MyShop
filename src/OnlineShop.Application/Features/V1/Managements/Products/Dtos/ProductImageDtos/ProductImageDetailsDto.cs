namespace OnlineShop.Application.Features.V1.Managements.Products.Dtos.ProductImageDtos;

public record ProductImageDetailsDto(
    long ImageId,
    string ImageUrl,
    bool IsMain,
    int DisplayOrder
);
