using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Erp;

public class SyncModel : PageModel
{
    private readonly ErpIntegrationService _erpIntegrationService;
    private readonly OrderToErpSyncService _orderToErpSyncService;

    public SyncModel(ErpIntegrationService erpIntegrationService, OrderToErpSyncService orderToErpSyncService)
    {
        _erpIntegrationService = erpIntegrationService;
        _orderToErpSyncService = orderToErpSyncService;
    }

    [TempData]
    public string? Message { get; set; }

    public List<ErpTransferLog> Logs { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Logs = await _erpIntegrationService.GetActiveWorkspaceLogsAsync(200);
    }

    public async Task<IActionResult> OnPostOrdersAsync()
    {
        var result = await _orderToErpSyncService.SyncAsync();
        Message = $"Siparis aktarimi tetiklendi. ERP={result.OrdersPushedToErp}, CozulenSatir={result.LinesResolved}, Kuyruk={result.LinesQueuedForReview}";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostStockPriceAsync()
    {
        var result = await _erpIntegrationService.SyncProductsAsync(includeStock: true, includePrice: true);
        Message = $"{result.OperationType}: Hedef={result.SystemsTargeted}, Basarili={result.SuccessCount}, Hatali={result.FailCount}, Urun={result.ProductCount}";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostStockAsync()
    {
        var result = await _erpIntegrationService.SyncProductsAsync(includeStock: true, includePrice: false);
        Message = $"{result.OperationType}: Hedef={result.SystemsTargeted}, Basarili={result.SuccessCount}, Hatali={result.FailCount}, Urun={result.ProductCount}";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostPriceAsync()
    {
        var result = await _erpIntegrationService.SyncProductsAsync(includeStock: false, includePrice: true);
        Message = $"{result.OperationType}: Hedef={result.SystemsTargeted}, Basarili={result.SuccessCount}, Hatali={result.FailCount}, Urun={result.ProductCount}";
        return RedirectToPage();
    }
}
