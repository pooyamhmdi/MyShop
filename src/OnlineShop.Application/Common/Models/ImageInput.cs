namespace OnlineShop.Application.Common.Models;

public record ImageInput(
    Stream Content,
    string FileName,
    string ContentType,
    bool IsMain,
    int DisplayOrder
);