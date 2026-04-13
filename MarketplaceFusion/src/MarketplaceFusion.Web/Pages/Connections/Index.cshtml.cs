using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Connections;

public class IndexModel : PageModel
{
    private readonly MarketplaceConnectionService _connectionService;
    private readonly WorkspaceService _workspaceService;

    public IndexModel(MarketplaceConnectionService connectionService, WorkspaceService workspaceService)
    {
        _connectionService = connectionService;
        _workspaceService = workspaceService;
    }

    [TempData]
    public string? Message { get; set; }

    [BindProperty]
    public string MarketplaceName { get; set; } = string.Empty;

    [BindProperty]
    public string ApiKey { get; set; } = string.Empty;

    [BindProperty]
    public string ApiSecret { get; set; } = string.Empty;

    [BindProperty]
    public string SellerCode { get; set; } = string.Empty;

    [BindProperty]
    public string? StoreName { get; set; }

    public string ActiveWorkspaceName { get; private set; } = "Workspace yok";
    public string? SelectedMarketplaceName { get; private set; }
    public List<ConnectionCardViewModel> Cards { get; private set; } = [];

    public async Task OnGetAsync(string? selected = null)
    {
        SelectedMarketplaceName = selected;
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!Enum.TryParse<Marketplace>(MarketplaceName, ignoreCase: true, out var marketplace) ||
            marketplace == Marketplace.Unknown)
        {
            Message = "Gecersiz pazaryeri secimi.";
            return RedirectToPage();
        }

        if (string.IsNullOrWhiteSpace(ApiKey) || string.IsNullOrWhiteSpace(ApiSecret) || string.IsNullOrWhiteSpace(SellerCode))
        {
            Message = "ApiKey, ApiSecret ve SellerCode zorunludur.";
            return RedirectToPage(new { selected = marketplace.ToString() });
        }

        var ok = await _connectionService.SaveActiveConnectionAsync(
            marketplace,
            new MarketplaceConnectionInput
            {
                ApiKey = ApiKey,
                ApiSecret = ApiSecret,
                SellerCode = SellerCode,
                StoreName = StoreName
            });

        Message = ok
            ? $"{marketplace} baglantisi kaydedildi."
            : "Aktif workspace bulunamadi. Once workspace sec.";

        return RedirectToPage(new { selected = marketplace.ToString() });
    }

    private async Task LoadAsync()
    {
        var activeUser = await _workspaceService.GetActiveAsync();
        ActiveWorkspaceName = activeUser?.DisplayName ?? "Workspace yok";

        var connections = await _connectionService.GetActiveUserConnectionsAsync();
        var marketplaces = Enum
            .GetValues<Marketplace>()
            .Where(x => x != Marketplace.Unknown)
            .OrderBy(x => (int)x)
            .ToList();

        Cards = marketplaces.Select(marketplace =>
        {
            var existing = connections.FirstOrDefault(x => x.Marketplace == marketplace);
            return new ConnectionCardViewModel
            {
                Marketplace = marketplace,
                AnchorId = $"market-{marketplace}",
                ApiKey = existing?.ApiKey ?? string.Empty,
                ApiSecret = existing?.ApiSecret ?? string.Empty,
                SellerCode = existing?.SellerCode ?? string.Empty,
                StoreName = existing?.StoreName,
                IsConfigured = existing?.IsConfigured ?? false,
                UpdatedAtUtc = existing?.UpdatedAtUtc
            };
        }).ToList();
    }

    public sealed class ConnectionCardViewModel
    {
        public required Marketplace Marketplace { get; init; }
        public required string AnchorId { get; init; }
        public required string ApiKey { get; init; }
        public required string ApiSecret { get; init; }
        public required string SellerCode { get; init; }
        public string? StoreName { get; init; }
        public bool IsConfigured { get; init; }
        public DateTime? UpdatedAtUtc { get; init; }
    }
}
