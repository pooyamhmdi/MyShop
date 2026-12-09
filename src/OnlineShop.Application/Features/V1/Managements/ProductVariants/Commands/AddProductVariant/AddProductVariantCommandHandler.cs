using MediatR;
using Microsoft.Extensions.Logging;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.AddProductVariant;
using OnlineShop.Application.Features.V1.Managements.Shared.Dtos.ProductImageDtos;
using OnlineShop.Domain.Entities.product;
using OnlineShop.Domain.Entities.specification;

namespace OnlineShop.Application.Features.V1.Managements.ProductVariants.Commands.AddProductVariant
{
    public class AddProductVariantCommandHandler
        : IRequestHandler<AddProductVariantCommand, long>
    {
        private readonly IApplicationDbContext _context;
        private readonly IProductImageService _productImageService;
        private readonly ILogger<AddProductVariantCommandHandler> _logger;
        public AddProductVariantCommandHandler(
            IApplicationDbContext context,
            IProductImageService productImageService,
            ILogger<AddProductVariantCommandHandler> logger)
        {
            _context = context;
            _productImageService = productImageService;
            _logger = logger;
        }
        public async Task<long> Handle(AddProductVariantCommand request, CancellationToken cancellationToken)
        {
            var productVariant = new ProductVariant()
            {
                Name = request.Name.Trim(),
                SKU = request.SKU.Trim(),
                ProductId = request.ProductId,
                PurchasePrice = request.PurchasePrice,
                Price = request.Price,
                Stock = request.Stock
            };

            foreach (var value in request.SpecificationValues)
            {
                var specificationValue = new VariantSpecificationValue
                {
                    SpecificationId = value.SpecificationId,
                    SpecificationOptionId = value.SpecificationOptionId,
                    Value = value.Value
                };

                productVariant.SpecificationValues.Add(specificationValue);
            }

            IReadOnlyCollection<ProductImage> uploadedImages = Array.Empty<ProductImage>();

            try
            {
                uploadedImages = await _productImageService.UploadAsync(
                    request.Images ?? Array.Empty<ProductImageUploadDto>(),
                     cancellationToken);

                productVariant.Images = uploadedImages.ToList();

                await _context.ProductVariants.AddAsync(productVariant, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                return productVariant.Id;
            }
            catch
            {
                foreach (var image in uploadedImages)
                {
                    try
                    {
                        await _productImageService.DeleteFilesAsync(
                            new[] { image.ImageUrl },
                            CancellationToken.None);
                    }
                    catch (Exception cleanupException)
                    {
                        _logger.LogError(
                            cleanupException,
                            "Failed to clean up image {ImageUrl}.",
                            image.ImageUrl);
                    }
                }
                throw;
            }
        }

    }
}
