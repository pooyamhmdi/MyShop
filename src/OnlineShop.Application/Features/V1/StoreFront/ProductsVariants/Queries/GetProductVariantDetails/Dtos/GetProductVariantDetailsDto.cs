
namespace OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetProductVariantDetails.Dtos
{
    public class GetProductVariantDetailsDto
    {
        public long VariantId { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public IReadOnlyList<VariantSpecificationDto> Specifications { get; init; }
            = Array.Empty<VariantSpecificationDto>();
    }
}