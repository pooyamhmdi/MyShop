using OnlineShop.Api.Controllers.Requests.Shared;

namespace OnlineShop.Api.Controllers.Requests.Managements.ProductVariants
{
    public class AddProductVariantRequest
    {
        public string Name { get; set; }= string.Empty;
        public string SKU { get; set; }= string.Empty;
        public decimal PurchasePrice  { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public List<SpecificationValueRequest> SpecificationValues { get; set; } = new();
        public List<AddProductImageRequest> Images { get; set; }= new();
    }
}