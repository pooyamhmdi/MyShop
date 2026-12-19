using OnlineShop.Domain.Entities.specification;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetProductVariantDetails.Dtos
{
    public class VariantSpecificationDto
    {
        public long SpecificationId { get; init; }
        public string Name { get; init; } = string.Empty;
        public SpecificationType Type { get; init; }
        public string Value { get; init; } = string.Empty;
    }
}