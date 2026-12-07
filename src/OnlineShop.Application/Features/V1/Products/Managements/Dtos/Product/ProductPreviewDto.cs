namespace OnlineShop.Application.Features.V1.Products.Managements.Dtos.Product
{
    public record ProductPreviewDto(
        long ProductId,
        string Name,
        string BrandName,
        IReadOnlyCollection<string> CategoryNames,
        string? MainImageUrl,
        int VariantCount
    );
}