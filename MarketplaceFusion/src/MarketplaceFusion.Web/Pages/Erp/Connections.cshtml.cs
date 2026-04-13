using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Erp;

public class ConnectionsModel : PageModel
{
    private readonly ErpConnectionService _erpConnectionService;
    private readonly WorkspaceService _workspaceService;

    public ConnectionsModel(ErpConnectionService erpConnectionService, WorkspaceService workspaceService)
    {
        _erpConnectionService = erpConnectionService;
        _workspaceService = workspaceService;
    }

    [TempData]
    public string? Message { get; set; }

    [BindProperty]
    public string SystemKey { get; set; } = string.Empty;

    [BindProperty]
    public string ApiKey { get; set; } = string.Empty;

    [BindProperty]
    public string ApiSecret { get; set; } = string.Empty;

    [BindProperty]
    public string CompanyCode { get; set; } = string.Empty;

    [BindProperty]
    public string? DisplayName { get; set; }

    public string ActiveWorkspaceName { get; private set; } = "Workspace yok";
    public List<ConnectionCardViewModel> Cards { get; private set; } = [];

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (string.IsNullOrWhiteSpace(SystemKey) ||
            string.IsNullOrWhiteSpace(ApiKey) ||
            string.IsNullOrWhiteSpace(ApiSecret) ||
            string.IsNullOrWhiteSpace(CompanyCode))
        {
            Message = "Tum alanlar zorunludur.";
            return RedirectToPage();
        }

        var ok = await _erpConnectionService.SaveActiveConnectionAsync(
            SystemKey,
            new ErpConnectionInput
            {
                ApiKey = ApiKey,
                ApiSecret = ApiSecret,
                CompanyCode = CompanyCode,
                DisplayName = DisplayName
            });

        Message = ok
            ? $"{SystemKey} baglantisi kaydedildi."
            : "Aktif workspace bulunamadi.";

        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        ActiveWorkspaceName = (await _workspaceService.GetActiveAsync())?.DisplayName ?? "Workspace yok";

        var systems = _erpConnectionService.GetSystems();
        var connections = await _erpConnectionService.GetActiveUserConnectionsAsync();

        Cards = systems.Select(system =>
        {
            var existing = connections.FirstOrDefault(x =>
                string.Equals(x.SystemKey, system.SystemKey, StringComparison.OrdinalIgnoreCase));

            return new ConnectionCardViewModel
            {
                SystemKey = system.SystemKey,
                DisplayName = system.DisplayName,
                ApiKey = existing?.ApiKey ?? string.Empty,
                ApiSecret = existing?.ApiSecret ?? string.Empty,
                CompanyCode = existing?.CompanyCode ?? string.Empty,
                ConnectionName = existing?.DisplayName ?? system.DisplayName,
                IsConfigured = existing?.IsConfigured ?? false,
                UpdatedAtUtc = existing?.UpdatedAtUtc
            };
        }).ToList();
    }

    public sealed class ConnectionCardViewModel
    {
        public required string SystemKey { get; init; }
        public required string DisplayName { get; init; }
        public required string ApiKey { get; init; }
        public required string ApiSecret { get; init; }
        public required string CompanyCode { get; init; }
        public string? ConnectionName { get; init; }
        public bool IsConfigured { get; init; }
        public DateTime? UpdatedAtUtc { get; init; }
    }
}
