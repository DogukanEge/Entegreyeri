using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Services;

public sealed class SeoAnalyticsService
{
    private readonly IWorkspaceUserRepository _workspaceRepository;
    private readonly ISeoDraftRepository _seoDraftRepository;
    private readonly ISeoRankObservationRepository _observationRepository;

    public SeoAnalyticsService(
        IWorkspaceUserRepository workspaceRepository,
        ISeoDraftRepository seoDraftRepository,
        ISeoRankObservationRepository observationRepository)
    {
        _workspaceRepository = workspaceRepository;
        _seoDraftRepository = seoDraftRepository;
        _observationRepository = observationRepository;
    }

    public async Task<SeoAnalyticsSnapshot> GetSnapshotForActiveUserAsync(
        int trackingDays = 30,
        CancellationToken cancellationToken = default)
    {
        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return new SeoAnalyticsSnapshot
            {
                ActiveWorkspaceName = "Workspace yok",
                TotalDraftCount = 0,
                ReadyDraftCount = 0,
                ReadyRatePercent = 0,
                AverageSeoScore = 0,
                TotalObservationCount = 0,
                TrackingDays = trackingDays,
                Marketplaces = [],
                TopIssues = [],
                Recommendations = BuildRecommendations([], []),
                RecentObservations = []
            };
        }

        var drafts = await _seoDraftRepository.GetByWorkspaceAsync(activeUser.Id, cancellationToken);
        var observations = await _observationRepository.GetByWorkspaceAsync(activeUser.Id, take: 2000, cancellationToken);

        var fromUtc = DateTime.UtcNow.AddDays(-Math.Max(1, trackingDays));
        var scopedObservations = observations
            .Where(x => x.ObservedAtUtc >= fromUtc)
            .OrderByDescending(x => x.ObservedAtUtc)
            .ToList();

        var readyCount = drafts.Count(x =>
            string.Equals(x.Status, "Ready", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(x.Status, "Approved", StringComparison.OrdinalIgnoreCase));

        var readyRate = drafts.Count == 0
            ? 0
            : Math.Round(readyCount * 100d / drafts.Count, 2);

        var averageScore = drafts.Count == 0
            ? 0
            : Math.Round(drafts.Average(x => x.SeoScore), 2);

        var marketplaces = drafts
            .GroupBy(x => x.TargetMarketplace)
            .Select(group =>
            {
                var marketObservations = scopedObservations
                    .Where(x => x.Marketplace == group.Key)
                    .ToList();

                var impressions = marketObservations.Sum(x => x.Impressions);
                var clicks = marketObservations.Sum(x => x.Clicks);
                var orders = marketObservations.Sum(x => x.Orders);
                var revenue = marketObservations.Sum(x => x.Revenue);
                var adSpend = marketObservations.Sum(x => x.AdSpend);

                var ctr = impressions == 0 ? 0 : Math.Round(clicks * 100d / impressions, 2);
                var conversion = clicks == 0 ? 0 : Math.Round(orders * 100d / clicks, 2);
                var averageRank = marketObservations.Count == 0 ? 0 : Math.Round(marketObservations.Average(x => x.ObservedRank), 2);
                var roas = adSpend == 0 ? 0 : Math.Round((double)(revenue / adSpend), 2);

                var marketReady = group.Count(x =>
                    string.Equals(x.Status, "Ready", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(x.Status, "Approved", StringComparison.OrdinalIgnoreCase));

                return new SeoMarketplaceSnapshot
                {
                    Marketplace = group.Key,
                    DraftCount = group.Count(),
                    ReadyRatePercent = group.Count() == 0 ? 0 : Math.Round(marketReady * 100d / group.Count(), 2),
                    AverageSeoScore = Math.Round(group.Average(x => x.SeoScore), 2),
                    AverageRank = averageRank,
                    CtrPercent = ctr,
                    ConversionPercent = conversion,
                    Revenue = revenue,
                    AdSpend = adSpend,
                    Roas = roas
                };
            })
            .OrderBy(x => x.Marketplace)
            .ToList();

        var topIssues = drafts
            .SelectMany(x => x.Issues)
            .GroupBy(x => x.Code)
            .Select(group => new SeoIssueSummary
            {
                Code = group.Key,
                Count = group.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToList();

        return new SeoAnalyticsSnapshot
        {
            ActiveWorkspaceName = activeUser.DisplayName,
            TotalDraftCount = drafts.Count,
            ReadyDraftCount = readyCount,
            ReadyRatePercent = readyRate,
            AverageSeoScore = averageScore,
            TotalObservationCount = scopedObservations.Count,
            TrackingDays = trackingDays,
            Marketplaces = marketplaces,
            TopIssues = topIssues,
            Recommendations = BuildRecommendations(marketplaces, topIssues),
            RecentObservations = scopedObservations.Take(30).ToList()
        };
    }

    public async Task<bool> AddObservationForActiveUserAsync(
        SeoRankObservationInput input,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(input.Keyword))
        {
            return false;
        }

        if (input.ObservedRank <= 0 || input.Impressions < 0 || input.Clicks < 0 || input.Orders < 0 || input.Revenue < 0 || input.AdSpend < 0)
        {
            return false;
        }

        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return false;
        }

        var observation = new SeoRankObservation
        {
            WorkspaceUserId = activeUser.Id,
            Marketplace = input.Marketplace,
            Keyword = input.Keyword.Trim(),
            SourceProductId = string.IsNullOrWhiteSpace(input.SourceProductId) ? null : input.SourceProductId.Trim(),
            SourceVariantId = string.IsNullOrWhiteSpace(input.SourceVariantId) ? null : input.SourceVariantId.Trim(),
            ObservedRank = input.ObservedRank,
            Impressions = input.Impressions,
            Clicks = input.Clicks,
            Orders = input.Orders,
            Revenue = input.Revenue,
            AdSpend = input.AdSpend,
            ObservedAtUtc = input.ObservedAtUtc,
            Note = string.IsNullOrWhiteSpace(input.Note) ? null : input.Note.Trim()
        };

        await _observationRepository.AddAsync(observation, cancellationToken);
        return true;
    }

    private static List<SeoRecommendation> BuildRecommendations(
        IReadOnlyCollection<SeoMarketplaceSnapshot> marketplaces,
        IReadOnlyCollection<SeoIssueSummary> topIssues)
    {
        var recommendations = new List<SeoRecommendation>();

        if (marketplaces.Count == 0)
        {
            recommendations.Add(new SeoRecommendation
            {
                Priority = "High",
                Title = "SEO olcum verisi eksik",
                Detail = "Hic SEO taslagi veya performans gozlemi bulunmuyor.",
                SuggestedAction = "Once /Seo/Workbench ekranindan taslak uretip ardindan /Seo/Insights ekranina rank ve trafik verisi girin."
            });

            return recommendations;
        }

        foreach (var market in marketplaces)
        {
            if (market.ReadyRatePercent < 70)
            {
                recommendations.Add(new SeoRecommendation
                {
                    Priority = "High",
                    Title = $"{market.Marketplace}: Ready orani dusuk",
                    Detail = $"Ready orani %{market.ReadyRatePercent}. Metadata kalitesi yayin oncesinde yetersiz.",
                    SuggestedAction = "Title ve aciklama issue listesine gore duzeltilip taslaklar yeniden uretilmeli."
                });
            }

            if (market.AverageRank > 0 && market.AverageRank > 30)
            {
                recommendations.Add(new SeoRecommendation
                {
                    Priority = "High",
                    Title = $"{market.Marketplace}: Ortalama sira geride",
                    Detail = $"Ortalama sira {market.AverageRank}. Arama gorunurlugu zayif.",
                    SuggestedAction = "Baslikta ana nitelikleri ilk 70 karaktere al, kategori-ozellik uyumunu guclendir, sponsorlu anahtar kelime testi ac."
                });
            }

            if (market.CtrPercent > 0 && market.CtrPercent < 1.5)
            {
                recommendations.Add(new SeoRecommendation
                {
                    Priority = "Medium",
                    Title = $"{market.Marketplace}: CTR dusuk",
                    Detail = $"CTR %{market.CtrPercent}. Gosterim var ancak tiklama zayif.",
                    SuggestedAction = "Ilk gorsel, urun adi ve fiyat rekabeti birlikte A/B test edilmeli."
                });
            }

            if (market.ConversionPercent > 0 && market.ConversionPercent < 1)
            {
                recommendations.Add(new SeoRecommendation
                {
                    Priority = "Medium",
                    Title = $"{market.Marketplace}: Donusum dusuk",
                    Detail = $"Donusum %{market.ConversionPercent}. Tiklama satisa donusmuyor.",
                    SuggestedAction = "Aciklama, ozellik tablosu, yorum puani, kargo vaadi ve fiyat/stok senkronu birlikte optimize edilmeli."
                });
            }

            if (market.AdSpend > 0 && market.Roas > 0 && market.Roas < 2)
            {
                recommendations.Add(new SeoRecommendation
                {
                    Priority = "Medium",
                    Title = $"{market.Marketplace}: ROAS zayif",
                    Detail = $"ROAS {market.Roas}. Reklam harcamasi verimsiz.",
                    SuggestedAction = "Dusuk performansli kelimeleri kapat, yuksek donusen kelimelere butce kaydir."
                });
            }
        }

        var topIssue = topIssues.FirstOrDefault();
        if (topIssue is not null)
        {
            recommendations.Add(new SeoRecommendation
            {
                Priority = "Low",
                Title = "En sik issue odagi",
                Detail = $"En yaygin issue: {topIssue.Code} ({topIssue.Count} kez).",
                SuggestedAction = "Issue koduna ozel toplu duzeltme akisi tanimlayip taslaklari batch olarak yenileyin."
            });
        }

        return recommendations
            .OrderBy(x => x.Priority == "High" ? 0 : x.Priority == "Medium" ? 1 : 2)
            .Take(8)
            .ToList();
    }
}
