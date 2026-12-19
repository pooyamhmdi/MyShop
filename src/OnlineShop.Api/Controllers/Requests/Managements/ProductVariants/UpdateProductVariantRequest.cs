
namespace OnlineShop.Api.Controllers.Requests.Managements.ProductVariants
{
    public record UpdateProductVariantRequest(
        string Name,
        string SKU,
        decimal PurchasePrice,
        decimal Price,
        int Stock
    );
}