using MarketplaceFusion.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Trendyol;

public class IndexModel : PageModel
{
    private readonly TrendyolEndpointService _endpointService;

    public IndexModel(TrendyolEndpointService endpointService)
    {
        _endpointService = endpointService;
    }

    public TrendyolEndpointPreviewResult? Preview { get; private set; }

    public async Task OnGetAsync()
    {
        Preview = await _endpointService.BuildActivePreviewAsync(
            useStage: false,
            page: 0,
            size: 50,
            useApprovedEndpoint: true);
    }
}
