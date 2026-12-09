namespace OnlineShop.Application.Features.V1.Managements.Products.Dtos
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
