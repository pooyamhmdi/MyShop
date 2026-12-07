namespace OnlineShop.Application.Features.V1.Products.Managements.Dtos;

public record ProductImageUploadDto(
    Stream Content,
    string FileName,
    string ContentType,
    long Length,
    bool IsMain,
    int DisplayOrder
);