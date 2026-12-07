using OnlineShop.Api.Controllers.Requests.Shared;

namespace OnlineShop.Api.Controllers.Requests.Managements.Products;

public class AddProductRequest
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public long BrandId { get; set; }

    public List<long> CategoryIds { get; set; } = new();

    public List<AddProductImageRequest> Images { get; set; } = new();
}
