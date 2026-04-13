using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Abstractions;

public interface IErpTransferLogRepository
{
    Task AddAsync(ErpTransferLog log, CancellationToken cancellationToken = default);
    Task<List<ErpTransferLog>> GetByWorkspaceAsync(Guid workspaceUserId, int take = 200, CancellationToken cancellationToken = default);
}
