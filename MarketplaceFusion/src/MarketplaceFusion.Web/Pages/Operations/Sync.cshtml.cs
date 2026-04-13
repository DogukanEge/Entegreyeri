using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Operations;

public class SyncModel : PageModel
{
    private readonly CatalogBootstrapService _catalogBootstrapService;
    private readonly OrderToErpSyncService _orderToErpSyncService;
    private readonly DashboardService _dashboardService;

    public SyncModel(
        CatalogBootstrapService catalogBootstrapService,
        OrderToErpSyncService orderToErpSyncService,
        DashboardService dashboardService)
    {
        _catalogBootstrapService = catalogBootstrapService;
        _orderToErpSyncService = orderToErpSyncService;
        _dashboardService = dashboardService;
    }

    [TempData]
    public string? Message { get; set; }

    public DashboardSnapshot Snapshot { get; private set; } = new()
    {
        ActiveWorkspaceName = "Workspace yok",
        TrendyolConnected = false,
        HepsiburadaConnected = false,
        TrendyolApiProductCount = 0,
        HepsiburadaApiProductCount = 0,
        CanonicalProductCount = 0,
        AliasCount = 0,
        UnresolvedLineCount = 0,
        PushedErpOrderCount = 0,
        LatestPool = []
    };

    public async Task OnGetAsync()
    {
        Snapshot = await _dashboardService.GetSnapshotAsync();
    }

    public async Task<IActionResult> OnPostCatalogAsync()
    {
        var result = await _catalogBootstrapService.SyncAsync();
        Message = $"Catalog sync tamamlandi. Created={result.Created}, Merged={result.Merged}, Review={result.ManualReviewRequired}";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostOrdersAsync()
    {
        var result = await _orderToErpSyncService.SyncAsync();
        Message = $"Order sync tamamlandi. ERP={result.OrdersPushedToErp}, ResolvedLines={result.LinesResolved}, Queue={result.LinesQueuedForReview}";
        return RedirectToPage();
    }
}
