using System.Text.RegularExpressions;
using OnlineShop.Domain.Entities.product;

namespace OnlineShop.Application.Features.V1.StoreFront.ProductsVariants.Queries.GetRelatedProducts.Services;

public class ProductSimilarityService
{
    public List<ProductVariant> CalculateAndSortScores(
        List<ProductVariant> variants,
        ProductVariant currentVariant,
        List<long> categoryIds)
    {
        return variants
            .Select(x => new
            {
                Variant = x,
                Score =
                    (x.Product.BrandId == currentVariant.Product.BrandId ? 30 : 0)
                    +
                    CalculateCategoryScore(x.Product.Categories, categoryIds)
                    +
                    CalculateNameScore(
                        currentVariant.Product.Name,
                        x.Product.Name
                    )
            })
            .OrderByDescending(x => x.Score)
            .Select(x => x.Variant)
            .ToList();
    }

    private int CalculateCategoryScore(
        ICollection<ProductCategory> candidateCategories,
        List<long> currentCategoryIds)
    {
        var commonCategoriesCount = candidateCategories.Count(c =>
            currentCategoryIds.Contains(c.CategoryId)
        );

        return (int)(
            (double)commonCategoriesCount / currentCategoryIds.Count * 40
        );
    }

    private int CalculateNameScore(
        string currentName,
        string candidateName)
    {
        var currentWords = GetWords(currentName);
        var candidateWords = GetWords(candidateName);

        if (currentWords.Length == 0)
            return 0;

        var commonWordsCount = currentWords
            .Intersect(candidateWords, StringComparer.OrdinalIgnoreCase)
            .Count();

        return (int)(
            (double)commonWordsCount / currentWords.Length * 30
        );
    }

    private string[] GetWords(string name)
    {
        name = Regex.Replace(name, @"[^\w\s]", "");

        return name.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries
        );
    }
}