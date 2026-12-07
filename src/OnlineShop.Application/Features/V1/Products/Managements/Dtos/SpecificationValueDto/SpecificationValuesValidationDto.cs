namespace OnlineShop.Application.Features.V1.Products.Managements.Dtos.SpecificationValueDto
{
    public record SpecificationValuesValidationDto(
        long ProductId,
        IReadOnlyCollection<SpecificationValueInputDto> Values);

}