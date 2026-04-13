using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Pools;

public class HepsiburadaModel : PageModel
{
    private readonly MarketplaceApiCatalogService _apiCatalogService;
    private readonly MarketplaceConnectionService _connectionService;

    public HepsiburadaModel(
        MarketplaceApiCatalogService apiCatalogService,
        MarketplaceConnectionService connectionService)
    {
        _apiCatalogService = apiCatalogService;
        _connectionService = connectionService;
    }

    [TempData]
    public string? Message { get; set; }

    public string ActiveWorkspaceName { get; private set; } = "Workspace yok";
    public bool IsConnected { get; private set; }
    public List<MarketplaceApiProduct> Products { get; private set; } = [];
    public int VariantCount { get; private set; }

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostPullAsync()
    {
        var result = await _apiCatalogService.PullForActiveUserAsync(Marketplace.Hepsiburada);
        if (result.ConnectionMissing)
        {
            Message = "Hepsiburada baglantisi eksik. Once baglanti bilgilerini kaydet.";
            return RedirectToPage();
        }

        Message = $"Hepsiburada urun havuzu guncellendi. Urun={result.ProductCount}, Varyant={result.VariantCount}";
        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var (user, connection) = await _connectionService.GetActiveConnectionAsync(Marketplace.Hepsiburada);
        ActiveWorkspaceName = user?.DisplayName ?? "Workspace yok";
        IsConnected = connection?.IsConfigured == true;

        var (_, products) = await _apiCatalogService.GetForActiveUserAsync(Marketplace.Hepsiburada);
        Products = products;
        VariantCount = products.Sum(x => x.Variants.Count);
    }
}
