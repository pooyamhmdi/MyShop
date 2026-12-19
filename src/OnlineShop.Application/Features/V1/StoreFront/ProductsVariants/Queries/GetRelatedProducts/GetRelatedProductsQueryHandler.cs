using System.Collections.Generic;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Interfaces;
using OnlineShop.Application.Features.V1.StoreFront.ProductVariants.Dtos;
using OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedProducts.Services;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedProducts
{
    public class GetRelatedProductsQueryHandler
        : IRequestHandler<GetRelatedProductsQuery, IReadOnlyList<ProductPreviewDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ProductSimilarityService _similarityService;

        public GetRelatedProductsQueryHandler(
            IApplicationDbContext context,
            ProductSimilarityService similarityService)
        {
            _context = context;
            _similarityService = similarityService;
        }

        public async Task<IReadOnlyList<ProductPreviewDto>> Handle(
            GetRelatedProductsQuery request,
            CancellationToken cancellationToken)
        {
            var currentVariant = await _context.ProductVariants
                .AsNoTracking()
                .Include(x => x.Product)
                    .ThenInclude(x => x.Categories)
                .FirstOrDefaultAsync(
                    x => x.Id == request.variantId,
                    cancellationToken
                );

            if (currentVariant is null)
                throw new KeyNotFoundException("Product variant not found.");

            var categoryIds = currentVariant.Product.Categories
                .Select(x => x.CategoryId)
                .ToList();

            if (categoryIds.Count == 0)
                return Array.Empty<ProductPreviewDto>();

            var currentPrice = currentVariant.Price;
            var minPrice = currentPrice * 0.9m;
            var maxPrice = currentPrice * 1.1m;

            var candidateVariants = await _context.ProductVariants
                .AsNoTracking()
                .Include(x => x.Product)
                    .ThenInclude(x => x.Categories)
                .Include(x => x.Product)
                    .ThenInclude(x => x.Images)
                .Include(x => x.Images)
                .Where(x =>
                    x.ProductId != currentVariant.ProductId &&
                    x.Price >= minPrice &&
                    x.Price <= maxPrice &&
                    x.Product.Categories.Any(c =>
                        categoryIds.Contains(c.CategoryId)
                    )
                )
                .ToListAsync(cancellationToken);

            var relatedVariants = candidateVariants
                .GroupBy(x => x.ProductId)
                .Select(g => g
                    .OrderBy(x => Math.Abs(x.Price - currentPrice))
                    .First()
                )
                .ToList();

            var sortedVariants = _similarityService.CalculateAndSortScores(
                relatedVariants,
                currentVariant,
                categoryIds
            );

            var result = sortedVariants
                .Select(x => new ProductPreviewDto(
                    VariantId: x.Id,
                    ProductId: x.ProductId,
                    DisplayName: $"{x.Product.Name} - {x.Name}",
                    Price: x.Price,
                    MainImageUrl: x.Images
                        .Where(i => i.IsMain)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault()
                        ?? x.Product.Images
                            .Where(i => i.IsMain)
                            .Select(i => i.ImageUrl)
                            .FirstOrDefault()
                ))
                .ToList();

            return result;
        }
    }
}