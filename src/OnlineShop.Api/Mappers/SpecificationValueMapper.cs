using OnlineShop.Api.Controllers.Requests;
using OnlineShop.Api.Controllers.Requests.Managements.ProductVariants;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Dtos.SpecificationValueDto;

namespace OnlineShop.Api.Mappers
{
    public static class SpecificationValueMapper
    {
        public static IReadOnlyList<SpecificationValueInputDto> Map(IReadOnlyList<SpecificationValueRequest> specificationValues)
        {
            return specificationValues.Select(x => new SpecificationValueInputDto
            (
                x.SpecificationId,
                x.SpecificationOptionId,
                x.Value
            )).ToList();
        }
    }
}