namespace OnlineShop.Application.Features.V1.Products.Managements.Dtos.SpecificationValueDto;

public record SpecificationValueInputDto(
    long SpecificationId,
    long? SpecificationOptionId,
    string? Value
);