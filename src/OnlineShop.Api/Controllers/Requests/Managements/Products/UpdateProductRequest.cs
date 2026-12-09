namespace OnlineShop.Api.Controllers.Requests.Managements.Products;

public record UpdateProductRequest(
    string Name,
    string Description,
    long BrandId,
    IReadOnlyCollection<long> CategoryIds
);