using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Matching;

namespace MarketplaceFusion.Application.Services;

public sealed class ProductMatcher : IProductMatcher
{
    public ProductMatchDecision MatchProduct(MarketplaceProductSnapshot snapshot, IReadOnlyCollection<CanonicalProduct> catalog)
    {
        return MatchCore(snapshot.SellerSku, snapshot.Barcode, snapshot.Title, snapshot.Brand, snapshot.ModelCode, catalog);
    }

    public ProductMatchDecision MatchOrderLine(MarketplaceOrderLine line, IReadOnlyCollection<CanonicalProduct> catalog)
    {
        return MatchCore(line.SellerSku, line.Barcode, line.ProductTitle, line.Brand, line.ModelCode, catalog);
    }

    private static ProductMatchDecision MatchCore(
        string? sellerSku,
        string? barcode,
        string title,
        string? brand,
        string? modelCode,
        IReadOnlyCollection<CanonicalProduct> catalog)
    {
        if (!string.IsNullOrWhiteSpace(barcode))
        {
            var barcodeMatch = catalog.FirstOrDefault(p =>
                string.Equals(p.PreferredBarcode, barcode, StringComparison.OrdinalIgnoreCase) ||
                p.Aliases.Any(a => string.Equals(a.Barcode, barcode, StringComparison.OrdinalIgnoreCase)));

            if (barcodeMatch is not null)
            {
                return new ProductMatchDecision
                {
                    Product = barcodeMatch,
                    Confidence = 1.00,
                    Reason = "Barcode exact match"
                };
            }
        }

        if (!string.IsNullOrWhiteSpace(sellerSku))
        {
            var skuMatch = catalog.FirstOrDefault(p =>
                string.Equals(p.CanonicalSku, sellerSku, StringComparison.OrdinalIgnoreCase) ||
                p.Aliases.Any(a => string.Equals(a.SellerSku, sellerSku, StringComparison.OrdinalIgnoreCase)));

            if (skuMatch is not null)
            {
                return new ProductMatchDecision
                {
                    Product = skuMatch,
                    Confidence = 0.95,
                    Reason = "SKU exact match"
                };
            }
        }

        var titleTokens = TextNormalizer.Tokens(title);
        var brandNorm = TextNormalizer.Normalize(brand);
        var modelNorm = TextNormalizer.Normalize(modelCode);

        CanonicalProduct? best = null;
        double bestScore = 0;

        foreach (var candidate in catalog)
        {
            double score = 0;

            if (!string.IsNullOrWhiteSpace(brandNorm) &&
                string.Equals(TextNormalizer.Normalize(candidate.Brand), brandNorm, StringComparison.Ordinal))
            {
                score += 0.25;
            }

            if (!string.IsNullOrWhiteSpace(modelNorm) &&
                string.Equals(TextNormalizer.Normalize(candidate.ModelCode), modelNorm, StringComparison.Ordinal))
            {
                score += 0.30;
            }

            var candidateTokens = TextNormalizer.Tokens(candidate.DisplayName);
            if (candidateTokens.Count > 0 && titleTokens.Count > 0)
            {
                var intersection = candidateTokens.Intersect(titleTokens).Count();
                var union = candidateTokens.Union(titleTokens).Count();
                var tokenScore = union == 0 ? 0 : (double)intersection / union;
                score += tokenScore * 0.45;
            }

            if (score > bestScore)
            {
                bestScore = score;
                best = candidate;
            }
        }

        if (best is null || bestScore < 0.55)
        {
            return new ProductMatchDecision
            {
                Product = null,
                Confidence = bestScore,
                Reason = "No strong candidate"
            };
        }

        return new ProductMatchDecision
        {
            Product = best,
            Confidence = bestScore,
            Reason = "Fuzzy match by brand/model/title"
        };
    }
}
