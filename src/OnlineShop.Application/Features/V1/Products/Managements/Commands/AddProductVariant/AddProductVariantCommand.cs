using MediatR;
using OnlineShop.Application.Features.V1.Products.Managements.Dtos.SpecificationValueDto;
using OnlineShop.Application.Features.V1.Products.Managements.Dtos;

namespace OnlineShop.Application.Features.V1.Products.Admin.Commands.AddProductVariant;

public record AddProductVariantCommand(
    long ProductId,
    string Name,
    string SKU,
    decimal PurchasePrice,
    decimal Price,
    int Stock,
    IReadOnlyCollection<SpecificationValueInputDto> SpecificationValues,
    IReadOnlyCollection<ProductImageUploadDto>? Images = null
) : IRequest<long>;
