namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Dtos.SpecificationValueDto
{
    public record SpecificationValuesValidationDto(
        long ProductId,
        IReadOnlyCollection<SpecificationValueInputDto> Values);

}
