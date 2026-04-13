using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Seo;

public class WorkbenchModel : PageModel
{
    private readonly SeoService _seoService;

    public WorkbenchModel(SeoService seoService)
    {
        _seoService = seoService;
    }

    [TempData]
    public string? Message { get; set; }

    [BindProperty]
    public string SourceKind { get; set; } = SeoService.SourceLabelMarketplacePool;

    [BindProperty]
    public string SourceMarketplaceName { get; set; } = Marketplace.Trendyol.ToString();

    [BindProperty]
    public string TargetMarketplaceName { get; set; } = Marketplace.Trendyol.ToString();

    [BindProperty]
    public Guid DraftId { get; set; }

    [BindProperty]
    public string DraftStatus { get; set; } = "NeedsReview";

    public string ActiveWorkspaceName { get; private set; } = "Workspace yok";
    public List<SeoDraft> Drafts { get; private set; } = [];
    public string? SelectedTargetName { get; private set; }

    public async Task OnGetAsync(string? target = null)
    {
        SelectedTargetName = target;
        await LoadAsync(target);
    }

    public async Task<IActionResult> OnPostGenerateAsync()
    {
        if (!Enum.TryParse<Marketplace>(TargetMarketplaceName, true, out var targetMarketplace) ||
            targetMarketplace == Marketplace.Unknown)
        {
            Message = "Gecersiz hedef pazaryeri secimi.";
            return RedirectToPage();
        }

        if (string.Equals(SourceKind, SeoService.SourceLabelCanonicalPool, StringComparison.OrdinalIgnoreCase))
        {
            var result = await _seoService.GenerateFromCanonicalPoolForActiveUserAsync(targetMarketplace);
            Message = BuildGenerationMessage(result);
            return RedirectToPage(new { target = targetMarketplace.ToString() });
        }

        if (!Enum.TryParse<Marketplace>(SourceMarketplaceName, true, out var sourceMarketplace) ||
            sourceMarketplace == Marketplace.Unknown)
        {
            Message = "Gecersiz kaynak pazaryeri secimi.";
            return RedirectToPage();
        }

        var marketplaceResult = await _seoService.GenerateFromMarketplacePoolForActiveUserAsync(sourceMarketplace, targetMarketplace);
        Message = BuildGenerationMessage(marketplaceResult);
        return RedirectToPage(new { target = targetMarketplace.ToString() });
    }

    public async Task<IActionResult> OnPostSetStatusAsync(string? target = null)
    {
        var ok = await _seoService.UpdateDraftStatusForActiveUserAsync(DraftId, DraftStatus);
        Message = ok ? "SEO taslak durumu guncellendi." : "Taslak bulunamadi veya durum gecersiz.";
        return RedirectToPage(new { target });
    }

    private async Task LoadAsync(string? target)
    {
        Marketplace? filterMarketplace = null;
        if (!string.IsNullOrWhiteSpace(target) &&
            Enum.TryParse<Marketplace>(target, true, out var parsed) &&
            parsed != Marketplace.Unknown)
        {
            filterMarketplace = parsed;
            TargetMarketplaceName = parsed.ToString();
        }

        var (user, drafts) = await _seoService.GetDraftsForActiveUserAsync(filterMarketplace);
        ActiveWorkspaceName = user?.DisplayName ?? "Workspace yok";
        Drafts = drafts;
    }

    private static string BuildGenerationMessage(Application.Models.SeoGenerationResult result)
    {
        if (result.WorkspaceMissing)
        {
            return "Aktif workspace yok. Once workspace secmelisin.";
        }

        if (result.SourceEmpty)
        {
            return "Kaynak havuz bos. Once urunleri cekip havuzu doldur.";
        }

        return $"SEO taslaklari olusturuldu. Urun={result.ProductCount}, Taslak={result.DraftCount}, Ready={result.ReadyCount}, Review={result.NeedsReviewCount}";
    }
}
