namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Dtos.SpecificationValueDto;

public record SpecificationValueInputDto(
    long SpecificationId,
    long? SpecificationOptionId,
    string? Value
);
