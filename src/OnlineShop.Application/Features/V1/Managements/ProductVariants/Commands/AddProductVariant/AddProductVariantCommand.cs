using MediatR;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Dtos.SpecificationValueDto;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.AddProductVariant;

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
