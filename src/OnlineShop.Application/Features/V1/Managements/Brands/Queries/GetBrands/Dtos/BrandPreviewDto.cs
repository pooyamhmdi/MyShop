namespace OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrands.Dtos;

public record BrandPreviewDto(
    long Id,
    string Name,
    bool IsDeleted,
    int ProductsCount
);