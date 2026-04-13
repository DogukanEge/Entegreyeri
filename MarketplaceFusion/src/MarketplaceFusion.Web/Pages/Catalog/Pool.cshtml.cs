using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MarketplaceFusion.Web.Pages.Catalog;

public class PoolModel : PageModel
{
    private readonly ICanonicalCatalogRepository _catalogRepository;

    public PoolModel(ICanonicalCatalogRepository catalogRepository)
    {
        _catalogRepository = catalogRepository;
    }

    public List<CanonicalProduct> Products { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Products = (await _catalogRepository.GetAllAsync())
            .OrderByDescending(x => x.Aliases.Count)
            .ThenBy(x => x.DisplayName)
            .ToList();
    }
}
