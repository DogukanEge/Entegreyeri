using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Seo;

public class InsightsModel : PageModel
{
    private readonly SeoAnalyticsService _analyticsService;

    public InsightsModel(SeoAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [TempData]
    public string? Message { get; set; }

    [BindProperty]
    public string MarketplaceName { get; set; } = Marketplace.Trendyol.ToString();

    [BindProperty]
    public string Keyword { get; set; } = string.Empty;

    [BindProperty]
    public string? SourceProductId { get; set; }

    [BindProperty]
    public string? SourceVariantId { get; set; }

    [BindProperty]
    public int ObservedRank { get; set; } = 30;

    [BindProperty]
    public int Impressions { get; set; }

    [BindProperty]
    public int Clicks { get; set; }

    [BindProperty]
    public int Orders { get; set; }

    [BindProperty]
    public decimal Revenue { get; set; }

    [BindProperty]
    public decimal AdSpend { get; set; }

    [BindProperty]
    public string? Note { get; set; }

    [BindProperty]
    public DateTime ObservedAtLocal { get; set; } = DateTime.Now;

    public int TrackingDays { get; private set; } = 30;
    public SeoAnalyticsSnapshot Snapshot { get; private set; } = new()
    {
        ActiveWorkspaceName = "Workspace yok",
        TotalDraftCount = 0,
        ReadyDraftCount = 0,
        ReadyRatePercent = 0,
        AverageSeoScore = 0,
        TotalObservationCount = 0,
        TrackingDays = 30,
        Marketplaces = [],
        TopIssues = [],
        Recommendations = [],
        RecentObservations = []
    };

    public async Task OnGetAsync(int days = 30)
    {
        await LoadSnapshotAsync(days);
    }

    public async Task<IActionResult> OnPostAddObservationAsync(int days = 30)
    {
        var trackingDays = NormalizeDays(days);
        if (!Enum.TryParse<Marketplace>(MarketplaceName, true, out var marketplace) || marketplace == Marketplace.Unknown)
        {
            Message = "Gecersiz pazaryeri secimi.";
            return RedirectToPage(new { days = trackingDays });
        }

        var observedUtc = DateTime.SpecifyKind(ObservedAtLocal, DateTimeKind.Local).ToUniversalTime();
        var ok = await _analyticsService.AddObservationForActiveUserAsync(new SeoRankObservationInput
        {
            Marketplace = marketplace,
            Keyword = Keyword,
            SourceProductId = SourceProductId,
            SourceVariantId = SourceVariantId,
            ObservedRank = ObservedRank,
            Impressions = Impressions,
            Clicks = Clicks,
            Orders = Orders,
            Revenue = Revenue,
            AdSpend = AdSpend,
            ObservedAtUtc = observedUtc,
            Note = Note
        });

        Message = ok
            ? "Rank/KPI gozlemi kaydedildi."
            : "Kayit yapilamadi. Zorunlu alanlari ve sayisal degerleri kontrol et.";

        return RedirectToPage(new { days = trackingDays });
    }

    private async Task LoadSnapshotAsync(int days)
    {
        TrackingDays = NormalizeDays(days);
        Snapshot = await _analyticsService.GetSnapshotForActiveUserAsync(TrackingDays);
    }

    private static int NormalizeDays(int days)
    {
        return Math.Clamp(days <= 0 ? 30 : days, 7, 180);
    }
}
