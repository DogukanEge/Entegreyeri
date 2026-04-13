using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Application.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages;

public class IndexModel : PageModel
{
    private readonly DashboardService _dashboardService;

    public IndexModel(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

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
}
