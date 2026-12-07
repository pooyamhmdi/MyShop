namespace OnlineShop.Application.Features.V1.Products.Managements.Queries.GetProductPreviews
{
    public record ProductPreviewFilter(
        string? SearchTerm,
        long? BrandId,
        long? CategoryId,
        ProductPreviewSortBy? SortBy
    );
}