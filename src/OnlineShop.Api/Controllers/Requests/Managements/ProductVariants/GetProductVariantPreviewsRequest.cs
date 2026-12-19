using OnlineShop.Application.Features.V1.Managements.ProductVariants.Queries.GetProductVariantPreviews;


namespace OnlineShop.Api.Controllers.Requests.Managements.ProductVariants
{
    public record GetProductVariantPreviewsRequest(
        int PageNumber = 1,
        int PageSize = 10,
        string? SearchTerm = null,
        long? ProductId = null,
        long? BrandId = null,
        long? CategoryId = null,
        ProductVariantPreviewSortBy? SortBy = null
    );
}