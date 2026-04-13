using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Matching;

namespace MarketplaceFusion.Application.Abstractions;

public interface IUnresolvedQueueRepository
{
    Task EnqueueAsync(UnresolvedOrderLine line, CancellationToken cancellationToken = default);
    Task<List<UnresolvedOrderLine>> GetAllAsync(CancellationToken cancellationToken = default);
    Task ResolveAsync(string orderNumber, string externalLineId, CanonicalProduct mappedProduct, CancellationToken cancellationToken = default);
}
