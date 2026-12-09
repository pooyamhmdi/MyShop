namespace OnlineShop.Application.Features.V1.Managements.Products.Queries.GetProductPreviews
{
    public record ProductPreviewFilter(
        string? SearchTerm,
        long? BrandId,
        long? CategoryId,
        ProductPreviewSortBy? SortBy
    );
}
