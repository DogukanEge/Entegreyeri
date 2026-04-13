using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Matching;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Matching;

public class ReviewModel : PageModel
{
    private readonly IUnresolvedQueueRepository _queueRepository;
    private readonly ICanonicalCatalogRepository _catalogRepository;

    public ReviewModel(IUnresolvedQueueRepository queueRepository, ICanonicalCatalogRepository catalogRepository)
    {
        _queueRepository = queueRepository;
        _catalogRepository = catalogRepository;
    }

    [TempData]
    public string? Message { get; set; }

    public List<UnresolvedOrderLine> UnresolvedLines { get; private set; } = [];
    public List<CanonicalProduct> Products { get; private set; } = [];

    public async Task OnGetAsync()
    {
        UnresolvedLines = await _queueRepository.GetAllAsync();
        Products = await _catalogRepository.GetAllAsync();
    }

    public async Task<IActionResult> OnPostResolveAsync(string orderNumber, string externalLineId, Guid productId)
    {
        var product = (await _catalogRepository.GetAllAsync()).FirstOrDefault(p => p.Id == productId);
        if (product is null)
        {
            Message = "Secilen urun bulunamadi";
            return RedirectToPage();
        }

        await _queueRepository.ResolveAsync(orderNumber, externalLineId, product);
        Message = $"{orderNumber}/{externalLineId} satiri cozuldu -> {product.CanonicalSku}";
        return RedirectToPage();
    }
}
