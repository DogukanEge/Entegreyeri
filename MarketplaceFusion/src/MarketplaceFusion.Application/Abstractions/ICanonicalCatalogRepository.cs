using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Abstractions;

public interface ICanonicalCatalogRepository
{
    Task<List<CanonicalProduct>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CanonicalProduct?> FindByAliasAsync(Marketplace marketplace, string externalProductId, CancellationToken cancellationToken = default);
    Task AddAsync(CanonicalProduct product, CancellationToken cancellationToken = default);
    Task UpdateAsync(CanonicalProduct product, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
