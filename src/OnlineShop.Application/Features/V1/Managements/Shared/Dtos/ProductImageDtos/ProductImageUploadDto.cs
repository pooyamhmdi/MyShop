namespace OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

public record ProductImageUploadDto(
    Stream Content,
    string FileName,
    string ContentType,
    long Length,
    bool IsMain,
    int DisplayOrder
);
