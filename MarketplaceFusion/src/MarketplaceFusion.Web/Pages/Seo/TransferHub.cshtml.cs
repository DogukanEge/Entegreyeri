using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Seo;

public class TransferHubModel : PageModel
{
    private readonly SeoTransferOrchestratorService _transferService;

    public TransferHubModel(SeoTransferOrchestratorService transferService)
    {
        _transferService = transferService;
    }

    [TempData]
    public string? Message { get; set; }

    [BindProperty]
    public string TargetMarketplaceName { get; set; } = Marketplace.Trendyol.ToString();

    [BindProperty]
    public int MinSeoScore { get; set; } = 82;

    [BindProperty]
    public bool ApprovedOnly { get; set; }

    [BindProperty]
    public int ExecuteCount { get; set; } = 100;

    public string ActiveWorkspaceName { get; private set; } = "Workspace yok";
    public List<SeoTransferTask> Tasks { get; private set; } = [];
    public string? SelectedTarget { get; private set; }

    public int QueuedCount => Tasks.Count(x => x.DecisionStatus == "Queued");
    public int BlockedCount => Tasks.Count(x => x.DecisionStatus == "Blocked");
    public int PublishedCount => Tasks.Count(x => x.DecisionStatus == "Published");

    public async Task OnGetAsync(string? target = null)
    {
        SelectedTarget = target;
        await LoadAsync(target);
    }

    public async Task<IActionResult> OnPostPlanAsync(string? target = null)
    {
        if (!Enum.TryParse<Marketplace>(TargetMarketplaceName, true, out var targetMarketplace) ||
            targetMarketplace == Marketplace.Unknown)
        {
            Message = "Gecersiz hedef pazaryeri secimi.";
            return RedirectToPage(new { target });
        }

        var result = await _transferService.PlanForActiveUserAsync(
            targetMarketplace,
            MinSeoScore,
            ApprovedOnly);

        if (result.WorkspaceMissing)
        {
            Message = "Aktif workspace yok.";
            return RedirectToPage(new { target = targetMarketplace.ToString() });
        }

        Message = $"Transfer plani hazirlandi. Evaluated={result.TotalEvaluated}, Queued={result.QueuedCount}, Blocked={result.BlockedCount}" +
                  (result.ConnectionMissing ? " | Not: API baglantisi eksik oldugu icin bloklanan kayitlar olabilir." : string.Empty);

        return RedirectToPage(new { target = targetMarketplace.ToString() });
    }

    public async Task<IActionResult> OnPostExecuteAsync(string? target = null)
    {
        if (!Enum.TryParse<Marketplace>(TargetMarketplaceName, true, out var targetMarketplace) ||
            targetMarketplace == Marketplace.Unknown)
        {
            Message = "Gecersiz hedef pazaryeri secimi.";
            return RedirectToPage(new { target });
        }

        var result = await _transferService.ExecuteQueuedForActiveUserAsync(
            targetMarketplace,
            maxCount: Math.Max(1, ExecuteCount));

        Message = result.WorkspaceMissing
            ? "Aktif workspace yok."
            : $"Transfer calisti. Published={result.PublishedCount}/{Math.Max(1, ExecuteCount)}";

        return RedirectToPage(new { target = targetMarketplace.ToString() });
    }

    private async Task LoadAsync(string? target)
    {
        Marketplace? filter = null;
        if (!string.IsNullOrWhiteSpace(target) &&
            Enum.TryParse<Marketplace>(target, true, out var parsed) &&
            parsed != Marketplace.Unknown)
        {
            filter = parsed;
            TargetMarketplaceName = parsed.ToString();
        }

        var (user, tasks) = await _transferService.GetQueueForActiveUserAsync(filter);
        ActiveWorkspaceName = user?.DisplayName ?? "Workspace yok";
        Tasks = tasks;
    }
}
