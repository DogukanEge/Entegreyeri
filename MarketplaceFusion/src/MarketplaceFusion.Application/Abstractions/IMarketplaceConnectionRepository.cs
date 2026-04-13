using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Abstractions;

public interface IMarketplaceConnectionRepository
{
    Task<MarketplaceConnection?> GetAsync(Guid workspaceUserId, Marketplace marketplace, CancellationToken cancellationToken = default);
    Task<List<MarketplaceConnection>> GetByWorkspaceAsync(Guid workspaceUserId, CancellationToken cancellationToken = default);
    Task UpsertAsync(MarketplaceConnection connection, CancellationToken cancellationToken = default);
}
