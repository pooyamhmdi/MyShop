using MediatR;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariantImages.Commands.AddVariantImages;

public record AddVariantImagesCommand(
    long VariantId,
    IReadOnlyCollection<ProductImageUploadDto> Images
) : IRequest<bool>;
