namespace OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

public record ProductImageDetailsDto(
    long ImageId,
    string ImageUrl,
    bool IsMain,
    int DisplayOrder
);
