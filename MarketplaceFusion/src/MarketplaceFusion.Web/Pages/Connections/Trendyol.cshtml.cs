using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using MarketplaceFusion.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Connections;

public class TrendyolModel : PageModel
{
    private readonly MarketplaceConnectionService _connectionService;
    private readonly TrendyolEndpointService _trendyolEndpointService;

    public TrendyolModel(
        MarketplaceConnectionService connectionService,
        TrendyolEndpointService trendyolEndpointService)
    {
        _connectionService = connectionService;
        _trendyolEndpointService = trendyolEndpointService;
    }

    [TempData]
    public string? Message { get; set; }

    [BindProperty]
    public string ApiKey { get; set; } = string.Empty;

    [BindProperty]
    public string ApiSecret { get; set; } = string.Empty;

    [BindProperty]
    public string SellerCode { get; set; } = string.Empty;

    [BindProperty]
    public string? StoreName { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool UseStage { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 0;

    [BindProperty(SupportsGet = true)]
    public int Size { get; set; } = 50;

    [BindProperty(SupportsGet = true)]
    public bool UseApprovedEndpoint { get; set; }

    public string? ProbeResponsePreview { get; private set; }
    public string ActiveWorkspaceName { get; private set; } = "Workspace yok";
    public MarketplaceConnection? CurrentConnection { get; private set; }
    public TrendyolEndpointPreviewResult? EndpointPreview { get; private set; }

    public async Task OnGetAsync()
    {
        await LoadAsync();
        await LoadEndpointPreviewAsync();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (string.IsNullOrWhiteSpace(ApiKey) || string.IsNullOrWhiteSpace(ApiSecret) || string.IsNullOrWhiteSpace(SellerCode))
        {
            Message = "ApiKey, ApiSecret ve SellerCode zorunludur.";
            return RedirectToPage();
        }

        var ok = await _connectionService.SaveActiveConnectionAsync(
            Marketplace.Trendyol,
            new MarketplaceConnectionInput
            {
                ApiKey = ApiKey,
                ApiSecret = ApiSecret,
                SellerCode = SellerCode,
                StoreName = StoreName
            });

        Message = ok
            ? "Trendyol baglantisi kaydedildi."
            : "Aktif workspace bulunamadi. Once workspace sec.";

        return RedirectToPage(new
        {
            UseStage,
            PageIndex,
            Size,
            UseApprovedEndpoint
        });
    }

    public async Task<IActionResult> OnPostProbeAsync()
    {
        await LoadAsync();
        await LoadEndpointPreviewAsync();

        var probe = await _trendyolEndpointService.ProbeAddressesAsync(UseStage);
        Message = probe.Success
            ? $"Trendyol probe basarili. HTTP={(probe.StatusCode?.ToString() ?? "-")}"
            : $"Trendyol probe basarisiz. {probe.Message}";

        ProbeResponsePreview = probe.ResponseSnippet;
        return Page();
    }

    private async Task LoadAsync()
    {
        var (user, connection) = await _connectionService.GetActiveConnectionAsync(Marketplace.Trendyol);
        ActiveWorkspaceName = user?.DisplayName ?? "Workspace yok";
        CurrentConnection = connection;

        if (connection is null)
        {
            return;
        }

        ApiKey = connection.ApiKey ?? string.Empty;
        ApiSecret = connection.ApiSecret ?? string.Empty;
        SellerCode = connection.SellerCode ?? string.Empty;
        StoreName = connection.StoreName;
    }

    private async Task LoadEndpointPreviewAsync()
    {
        EndpointPreview = await _trendyolEndpointService.BuildActivePreviewAsync(
            UseStage,
            PageIndex,
            Size,
            UseApprovedEndpoint);
    }
}
