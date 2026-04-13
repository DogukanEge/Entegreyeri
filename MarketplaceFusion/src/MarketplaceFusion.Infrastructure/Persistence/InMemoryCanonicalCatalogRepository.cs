using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Infrastructure.Persistence;

public sealed class InMemoryCanonicalCatalogRepository : ICanonicalCatalogRepository
{
    private readonly List<CanonicalProduct> _products = new();
    private readonly object _sync = new();

    public Task AddAsync(CanonicalProduct product, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            _products.Add(product);
        }

        return Task.CompletedTask;
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(_products.Count);
        }
    }

    public Task<CanonicalProduct?> FindByAliasAsync(Marketplace marketplace, string externalProductId, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var result = _products.FirstOrDefault(p => p.HasAlias(marketplace, externalProductId));
            return Task.FromResult(result);
        }
    }

    public Task<List<CanonicalProduct>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(_products.ToList());
        }
    }

    public Task UpdateAsync(CanonicalProduct product, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            var index = _products.FindIndex(p => p.Id == product.Id);
            if (index >= 0)
            {
                _products[index] = product;
            }
        }

        return Task.CompletedTask;
    }
}
