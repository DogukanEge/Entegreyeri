using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Connections;

public class HepsiburadaModel : PageModel
{
    private readonly MarketplaceConnectionService _connectionService;

    public HepsiburadaModel(MarketplaceConnectionService connectionService)
    {
        _connectionService = connectionService;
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

    public string ActiveWorkspaceName { get; private set; } = "Workspace yok";
    public MarketplaceConnection? CurrentConnection { get; private set; }

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (string.IsNullOrWhiteSpace(ApiKey) || string.IsNullOrWhiteSpace(ApiSecret) || string.IsNullOrWhiteSpace(SellerCode))
        {
            Message = "ApiKey, ApiSecret ve SellerCode zorunludur.";
            return RedirectToPage();
        }

        var ok = await _connectionService.SaveActiveConnectionAsync(
            Marketplace.Hepsiburada,
            new MarketplaceConnectionInput
            {
                ApiKey = ApiKey,
                ApiSecret = ApiSecret,
                SellerCode = SellerCode,
                StoreName = StoreName
            });

        Message = ok
            ? "Hepsiburada baglantisi kaydedildi."
            : "Aktif workspace bulunamadi. Once workspace sec.";

        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var (user, connection) = await _connectionService.GetActiveConnectionAsync(Marketplace.Hepsiburada);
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
}
