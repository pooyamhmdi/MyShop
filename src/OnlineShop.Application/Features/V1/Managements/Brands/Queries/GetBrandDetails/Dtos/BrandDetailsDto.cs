namespace OnlineShop.Application.Features.V1.Managements.Brands.Queries.GetBrandDetails.Dtos;

public record BrandDetailsDto(
    long Id,
    string Name,
    bool IsDeleted,
    int ProductsCount,
    DateTime CreatedOn,
    DateTime? LastModifiedOn
);