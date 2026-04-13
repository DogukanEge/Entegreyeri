using System.Globalization;
using System.Text.RegularExpressions;
using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Services;

public sealed class SeoService
{
    public const string SourceLabelMarketplacePool = "MarketplacePool";
    public const string SourceLabelCanonicalPool = "CanonicalPool";

    private static readonly HashSet<string> PromotionWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "bedava",
        "ucretsiz",
        "hediye",
        "hediyeli",
        "kampanya",
        "indirim",
        "firsat"
    };

    private readonly IWorkspaceUserRepository _workspaceRepository;
    private readonly IMarketplaceApiProductRepository _marketplaceApiProductRepository;
    private readonly ICanonicalCatalogRepository _canonicalCatalogRepository;
    private readonly ISeoDraftRepository _seoDraftRepository;

    public SeoService(
        IWorkspaceUserRepository workspaceRepository,
        IMarketplaceApiProductRepository marketplaceApiProductRepository,
        ICanonicalCatalogRepository canonicalCatalogRepository,
        ISeoDraftRepository seoDraftRepository)
    {
        _workspaceRepository = workspaceRepository;
        _marketplaceApiProductRepository = marketplaceApiProductRepository;
        _canonicalCatalogRepository = canonicalCatalogRepository;
        _seoDraftRepository = seoDraftRepository;
    }

    public async Task<SeoGenerationResult> GenerateFromMarketplacePoolForActiveUserAsync(
        Marketplace sourceMarketplace,
        Marketplace targetMarketplace,
        CancellationToken cancellationToken = default)
    {
        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return new SeoGenerationResult
            {
                SourceLabel = SourceLabelMarketplacePool,
                SourceMarketplace = sourceMarketplace.ToString(),
                TargetMarketplace = targetMarketplace,
                ProductCount = 0,
                DraftCount = 0,
                ReadyCount = 0,
                NeedsReviewCount = 0,
                WorkspaceMissing = true,
                SourceEmpty = false
            };
        }

        var products = await _marketplaceApiProductRepository.GetAsync(activeUser.Id, sourceMarketplace, cancellationToken);
        if (products.Count == 0)
        {
            return new SeoGenerationResult
            {
                SourceLabel = SourceLabelMarketplacePool,
                SourceMarketplace = sourceMarketplace.ToString(),
                TargetMarketplace = targetMarketplace,
                ProductCount = 0,
                DraftCount = 0,
                ReadyCount = 0,
                NeedsReviewCount = 0,
                WorkspaceMissing = false,
                SourceEmpty = true
            };
        }

        var drafts = new List<SeoDraft>();
        foreach (var product in products)
        {
            if (product.Variants.Count == 0)
            {
                drafts.Add(BuildDraftFromMarketplaceProduct(
                    activeUser.Id,
                    sourceMarketplace,
                    targetMarketplace,
                    product,
                    variant: null));
                continue;
            }

            foreach (var variant in product.Variants)
            {
                drafts.Add(BuildDraftFromMarketplaceProduct(
                    activeUser.Id,
                    sourceMarketplace,
                    targetMarketplace,
                    product,
                    variant));
            }
        }

        await _seoDraftRepository.ReplaceScopeAsync(
            activeUser.Id,
            SourceLabelMarketplacePool,
            sourceMarketplace.ToString(),
            targetMarketplace,
            drafts,
            cancellationToken);

        return new SeoGenerationResult
        {
            SourceLabel = SourceLabelMarketplacePool,
            SourceMarketplace = sourceMarketplace.ToString(),
            TargetMarketplace = targetMarketplace,
            ProductCount = products.Count,
            DraftCount = drafts.Count,
            ReadyCount = drafts.Count(x => string.Equals(x.Status, "Ready", StringComparison.OrdinalIgnoreCase)),
            NeedsReviewCount = drafts.Count(x => string.Equals(x.Status, "NeedsReview", StringComparison.OrdinalIgnoreCase)),
            WorkspaceMissing = false,
            SourceEmpty = false
        };
    }

    public async Task<SeoGenerationResult> GenerateFromCanonicalPoolForActiveUserAsync(
        Marketplace targetMarketplace,
        CancellationToken cancellationToken = default)
    {
        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return new SeoGenerationResult
            {
                SourceLabel = SourceLabelCanonicalPool,
                SourceMarketplace = null,
                TargetMarketplace = targetMarketplace,
                ProductCount = 0,
                DraftCount = 0,
                ReadyCount = 0,
                NeedsReviewCount = 0,
                WorkspaceMissing = true,
                SourceEmpty = false
            };
        }

        var canonicalProducts = await _canonicalCatalogRepository.GetAllAsync(cancellationToken);
        if (canonicalProducts.Count == 0)
        {
            return new SeoGenerationResult
            {
                SourceLabel = SourceLabelCanonicalPool,
                SourceMarketplace = null,
                TargetMarketplace = targetMarketplace,
                ProductCount = 0,
                DraftCount = 0,
                ReadyCount = 0,
                NeedsReviewCount = 0,
                WorkspaceMissing = false,
                SourceEmpty = true
            };
        }

        var drafts = canonicalProducts
            .Select(product => BuildDraftFromCanonicalProduct(activeUser.Id, targetMarketplace, product))
            .ToList();

        await _seoDraftRepository.ReplaceScopeAsync(
            activeUser.Id,
            SourceLabelCanonicalPool,
            sourceMarketplace: null,
            targetMarketplace,
            drafts,
            cancellationToken);

        return new SeoGenerationResult
        {
            SourceLabel = SourceLabelCanonicalPool,
            SourceMarketplace = null,
            TargetMarketplace = targetMarketplace,
            ProductCount = canonicalProducts.Count,
            DraftCount = drafts.Count,
            ReadyCount = drafts.Count(x => string.Equals(x.Status, "Ready", StringComparison.OrdinalIgnoreCase)),
            NeedsReviewCount = drafts.Count(x => string.Equals(x.Status, "NeedsReview", StringComparison.OrdinalIgnoreCase)),
            WorkspaceMissing = false,
            SourceEmpty = false
        };
    }

    public async Task<(WorkspaceUser? User, List<SeoDraft> Drafts)> GetDraftsForActiveUserAsync(
        Marketplace? targetMarketplace = null,
        CancellationToken cancellationToken = default)
    {
        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return (null, []);
        }

        var drafts = await _seoDraftRepository.GetByWorkspaceAsync(activeUser.Id, cancellationToken);
        if (targetMarketplace is not null && targetMarketplace != Marketplace.Unknown)
        {
            drafts = drafts
                .Where(x => x.TargetMarketplace == targetMarketplace.Value)
                .ToList();
        }

        return (activeUser, drafts
            .OrderByDescending(x => x.UpdatedAtUtc)
            .ThenByDescending(x => x.SeoScore)
            .ToList());
    }

    public async Task<bool> UpdateDraftStatusForActiveUserAsync(
        Guid draftId,
        string status,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return false;
        }

        var normalizedStatus = status.Trim();
        var allowed = new[] { "Draft", "NeedsReview", "Ready", "Approved" };
        if (!allowed.Contains(normalizedStatus, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return false;
        }

        return await _seoDraftRepository.UpdateStatusAsync(activeUser.Id, draftId, normalizedStatus, cancellationToken);
    }

    private static SeoDraft BuildDraftFromMarketplaceProduct(
        Guid workspaceUserId,
        Marketplace sourceMarketplace,
        Marketplace targetMarketplace,
        MarketplaceApiProduct product,
        MarketplaceApiVariant? variant)
    {
        var policy = GetPolicy(targetMarketplace);
        var generatedTitle = BuildTitle(
            targetMarketplace,
            product.Brand,
            product.ModelCode,
            product.Title,
            variant?.Color,
            variant?.Size,
            policy.MaxTitleLength);

        var generatedDescription = BuildDescription(
            targetMarketplace,
            product.CategoryName,
            product.Brand,
            product.ModelCode,
            product.Title,
            variant?.Color,
            variant?.Size,
            variant?.Barcode,
            policy.MaxDescriptionLength);

        var issues = EvaluateIssues(
            targetMarketplace,
            generatedTitle,
            generatedDescription,
            product.Brand,
            product.ModelCode,
            variant?.Barcode,
            policy);

        var score = CalculateScore(issues);
        var hasError = issues.Any(x => string.Equals(x.Severity, "Error", StringComparison.OrdinalIgnoreCase));
        var status = score >= 85 && !hasError ? "Ready" : "NeedsReview";

        return new SeoDraft
        {
            WorkspaceUserId = workspaceUserId,
            TargetMarketplace = targetMarketplace,
            SourceLabel = SourceLabelMarketplacePool,
            SourceMarketplace = sourceMarketplace.ToString(),
            SourceProductId = product.ExternalProductId,
            SourceVariantId = variant?.VariantId,
            GeneratedTitle = generatedTitle,
            GeneratedDescription = generatedDescription,
            SeoScore = score,
            Status = status,
            Issues = issues,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    private static SeoDraft BuildDraftFromCanonicalProduct(
        Guid workspaceUserId,
        Marketplace targetMarketplace,
        CanonicalProduct product)
    {
        var policy = GetPolicy(targetMarketplace);
        var generatedTitle = BuildTitle(
            targetMarketplace,
            product.Brand,
            product.ModelCode,
            product.DisplayName,
            color: null,
            size: null,
            policy.MaxTitleLength);

        var generatedDescription = BuildDescription(
            targetMarketplace,
            categoryName: null,
            product.Brand,
            product.ModelCode,
            product.DisplayName,
            color: null,
            size: null,
            product.PreferredBarcode,
            policy.MaxDescriptionLength);

        var issues = EvaluateIssues(
            targetMarketplace,
            generatedTitle,
            generatedDescription,
            product.Brand,
            product.ModelCode,
            product.PreferredBarcode,
            policy);

        var score = CalculateScore(issues);
        var hasError = issues.Any(x => string.Equals(x.Severity, "Error", StringComparison.OrdinalIgnoreCase));
        var status = score >= 85 && !hasError ? "Ready" : "NeedsReview";

        return new SeoDraft
        {
            WorkspaceUserId = workspaceUserId,
            TargetMarketplace = targetMarketplace,
            SourceLabel = SourceLabelCanonicalPool,
            SourceMarketplace = null,
            SourceProductId = product.CanonicalSku,
            SourceVariantId = null,
            GeneratedTitle = generatedTitle,
            GeneratedDescription = generatedDescription,
            SeoScore = score,
            Status = status,
            Issues = issues,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    private static string BuildTitle(
        Marketplace targetMarketplace,
        string? brand,
        string? modelCode,
        string baseTitle,
        string? color,
        string? size,
        int maxLength)
    {
        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(brand))
        {
            parts.Add(CleanText(brand));
        }

        if (!string.IsNullOrWhiteSpace(modelCode))
        {
            parts.Add(CleanText(modelCode!).ToUpperInvariant());
        }

        parts.Add(CleanText(RemovePromotionWords(baseTitle)));

        if (!string.IsNullOrWhiteSpace(color))
        {
            parts.Add(CleanText(color));
        }

        if (!string.IsNullOrWhiteSpace(size))
        {
            parts.Add(CleanText(size));
        }

        var merged = DeduplicateTokens(parts);
        if (targetMarketplace == Marketplace.Hepsiburada)
        {
            merged = ToMarketplaceTitleCase(merged);
        }

        return TrimToLength(merged, maxLength);
    }

    private static string BuildDescription(
        Marketplace targetMarketplace,
        string? categoryName,
        string? brand,
        string? modelCode,
        string baseTitle,
        string? color,
        string? size,
        string? barcode,
        int maxLength)
    {
        var lines = new List<string>
        {
            $"{CleanText(baseTitle)} urunu {CleanText(categoryName ?? "genel kategori")} icin optimize edildi.",
            $"Marka: {CleanText(brand ?? "Belirtilmedi")} | Model: {CleanText(modelCode ?? "Belirtilmedi")}",
            $"Varyant: Renk {CleanText(color ?? "Belirtilmedi")} - Beden {CleanText(size ?? "Belirtilmedi")}",
            $"Barkod: {CleanText(barcode ?? "Belirtilmedi")}",
            "Kutu icerigi, materyal ve olcu bilgilerinin urun kartina net sekilde eklenmesi donusum oranini artirir."
        };

        if (targetMarketplace == Marketplace.Hepsiburada)
        {
            lines.Add("Aciklama iceriginde kampanya, firma iletisim bilgisi veya dis link kullanmayin.");
        }

        var description = string.Join(Environment.NewLine, lines.Select(x => RemovePromotionWords(x)));
        return TrimToLengthPreservingNewLines(description, maxLength);
    }

    private static List<SeoIssue> EvaluateIssues(
        Marketplace targetMarketplace,
        string generatedTitle,
        string generatedDescription,
        string? brand,
        string? modelCode,
        string? barcode,
        SeoPolicy policy)
    {
        var issues = new List<SeoIssue>();

        if (generatedTitle.Length > policy.MaxTitleLength)
        {
            issues.Add(new SeoIssue
            {
                Code = "TITLE_TOO_LONG",
                Message = $"Baslik hedef pazaryeri limiti olan {policy.MaxTitleLength} karakteri geciyor.",
                Severity = "Error"
            });
        }

        if (generatedDescription.Length > policy.MaxDescriptionLength)
        {
            issues.Add(new SeoIssue
            {
                Code = "DESCRIPTION_TOO_LONG",
                Message = $"Aciklama hedef pazaryeri limiti olan {policy.MaxDescriptionLength} karakteri geciyor.",
                Severity = "Error"
            });
        }

        if (generatedDescription.Length < 160)
        {
            issues.Add(new SeoIssue
            {
                Code = "DESCRIPTION_TOO_SHORT",
                Message = "Aciklama icerigi kisa. Daha detayli ozellik bilgisi eklenmeli.",
                Severity = "Warning"
            });
        }

        if (string.IsNullOrWhiteSpace(brand))
        {
            issues.Add(new SeoIssue
            {
                Code = "BRAND_MISSING",
                Message = "Marka bilgisi eksik. Baslikta marka olmadan kalite skoru duser.",
                Severity = "Warning"
            });
        }

        if (policy.BrandMustBePrefix && !string.IsNullOrWhiteSpace(brand))
        {
            if (!generatedTitle.StartsWith(brand.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                issues.Add(new SeoIssue
                {
                    Code = "BRAND_PREFIX_REQUIRED",
                    Message = "Hepsiburada kuralina gore urun adi marka ile baslamalidir.",
                    Severity = "Error"
                });
            }
        }

        if (policy.ModelCodeUpperCase && !string.IsNullOrWhiteSpace(modelCode) && modelCode.Any(char.IsDigit))
        {
            if (!generatedTitle.Contains(modelCode.ToUpperInvariant(), StringComparison.Ordinal))
            {
                issues.Add(new SeoIssue
                {
                    Code = "MODEL_CODE_CASE",
                    Message = "Model kodu buyuk harf formatinda baslikta yer almiyor.",
                    Severity = "Warning"
                });
            }
        }

        if (ContainsPromotionWord(generatedTitle) || ContainsPromotionWord(generatedDescription))
        {
            issues.Add(new SeoIssue
            {
                Code = "PROMOTIONAL_TEXT",
                Message = "Baslik veya aciklamada kampanya/reklam ifadesi bulundu.",
                Severity = "Error"
            });
        }

        if (targetMarketplace == Marketplace.Trendyol && !string.IsNullOrWhiteSpace(barcode) && barcode.Length > 40)
        {
            issues.Add(new SeoIssue
            {
                Code = "BARCODE_LIMIT",
                Message = "Trendyol urun aktariminda barkod uzunlugu 40 karakteri gecemez.",
                Severity = "Error"
            });
        }

        if (!generatedDescription.Contains(Environment.NewLine, StringComparison.Ordinal))
        {
            issues.Add(new SeoIssue
            {
                Code = "DESCRIPTION_PARAGRAPH",
                Message = "Aciklama tek paragraf. Okunabilirlik icin satir kirilimlari onerilir.",
                Severity = "Info"
            });
        }

        return issues;
    }

    private static int CalculateScore(IReadOnlyCollection<SeoIssue> issues)
    {
        var score = 100;

        foreach (var issue in issues)
        {
            if (string.Equals(issue.Severity, "Error", StringComparison.OrdinalIgnoreCase))
            {
                score -= 18;
                continue;
            }

            if (string.Equals(issue.Severity, "Warning", StringComparison.OrdinalIgnoreCase))
            {
                score -= 10;
                continue;
            }

            score -= 4;
        }

        return Math.Clamp(score, 0, 100);
    }

    private static bool ContainsPromotionWord(string value)
    {
        var normalized = Normalize(value);
        return PromotionWords.Any(word => normalized.Contains(Normalize(word), StringComparison.Ordinal));
    }

    private static string RemovePromotionWords(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var output = value;
        foreach (var word in PromotionWords)
        {
            output = Regex.Replace(
                output,
                $@"\b{Regex.Escape(word)}\b",
                string.Empty,
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        return CleanText(output);
    }

    private static string DeduplicateTokens(IEnumerable<string> tokens)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var output = new List<string>();

        foreach (var token in tokens)
        {
            var cleaned = CleanText(token);
            if (string.IsNullOrWhiteSpace(cleaned))
            {
                continue;
            }

            var key = Normalize(cleaned);
            if (!seen.Add(key))
            {
                continue;
            }

            output.Add(cleaned);
        }

        return string.Join(' ', output);
    }

    private static string TrimToLength(string value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var cleaned = CleanText(value);
        if (cleaned.Length <= maxLength)
        {
            return cleaned;
        }

        var candidate = cleaned[..maxLength];
        var lastSpace = candidate.LastIndexOf(' ');
        if (lastSpace > maxLength / 2)
        {
            candidate = candidate[..lastSpace];
        }

        return candidate.Trim();
    }

    private static string TrimToLengthPreservingNewLines(string value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var normalizedLines = value
            .Split(Environment.NewLine)
            .Select(CleanText)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        var rebuilt = string.Join(Environment.NewLine, normalizedLines);
        if (rebuilt.Length <= maxLength)
        {
            return rebuilt;
        }

        var candidate = rebuilt[..maxLength];
        var lastLineBreak = candidate.LastIndexOf(Environment.NewLine, StringComparison.Ordinal);
        if (lastLineBreak > maxLength / 3)
        {
            candidate = candidate[..lastLineBreak];
        }

        return candidate.Trim();
    }

    private static string ToMarketplaceTitleCase(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var textInfo = CultureInfo.GetCultureInfo("tr-TR").TextInfo;
        var tokens = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (var i = 0; i < tokens.Length; i++)
        {
            var token = tokens[i];
            if (token.Any(char.IsDigit))
            {
                tokens[i] = token.ToUpperInvariant();
                continue;
            }

            tokens[i] = textInfo.ToTitleCase(token.ToLowerInvariant());
        }

        return string.Join(' ', tokens);
    }

    private static string CleanText(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return Regex.Replace(value, @"\s+", " ").Trim();
    }

    private static string Normalize(string value)
    {
        var lowered = CleanText(value).ToLowerInvariant();
        return Regex.Replace(lowered, @"[^a-z0-9\s]", string.Empty);
    }

    private static SeoPolicy GetPolicy(Marketplace targetMarketplace)
    {
        return targetMarketplace switch
        {
            Marketplace.Trendyol => new SeoPolicy
            {
                MaxTitleLength = 100,
                MaxDescriptionLength = 30000,
                BrandMustBePrefix = false,
                ModelCodeUpperCase = false
            },
            Marketplace.Hepsiburada => new SeoPolicy
            {
                MaxTitleLength = 150,
                MaxDescriptionLength = 4000,
                BrandMustBePrefix = true,
                ModelCodeUpperCase = true
            },
            _ => new SeoPolicy
            {
                MaxTitleLength = 120,
                MaxDescriptionLength = 4000,
                BrandMustBePrefix = false,
                ModelCodeUpperCase = false
            }
        };
    }

    private sealed class SeoPolicy
    {
        public required int MaxTitleLength { get; init; }
        public required int MaxDescriptionLength { get; init; }
        public required bool BrandMustBePrefix { get; init; }
        public required bool ModelCodeUpperCase { get; init; }
    }
}
