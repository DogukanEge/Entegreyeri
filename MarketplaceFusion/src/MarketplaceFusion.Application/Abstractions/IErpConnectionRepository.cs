using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Abstractions;

public interface IErpConnectionRepository
{
    Task<ErpConnection?> GetAsync(Guid workspaceUserId, string systemKey, CancellationToken cancellationToken = default);
    Task<List<ErpConnection>> GetByWorkspaceAsync(Guid workspaceUserId, CancellationToken cancellationToken = default);
    Task UpsertAsync(ErpConnection connection, CancellationToken cancellationToken = default);
}
