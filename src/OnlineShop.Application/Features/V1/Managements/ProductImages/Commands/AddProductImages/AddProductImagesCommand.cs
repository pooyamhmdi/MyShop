using MediatR;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;

namespace OnlineShop.Application.Features.V1.Managements.ProductImages.Commands.AddProductImages;

public record AddProductImagesCommand(
    long ProductId,
    IReadOnlyCollection<ProductImageUploadDto> Images
) : IRequest<bool>;