namespace OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedVariants.Dtos
{
    public record RelatedVariantDto(
        long VariantId,
        string Name,
        decimal Price,
        string? MainImageUrl
    );
}