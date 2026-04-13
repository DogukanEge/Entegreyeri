using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Abstractions;

public interface ISeoTransferTaskRepository
{
    Task<List<SeoTransferTask>> GetByWorkspaceAsync(
        Guid workspaceUserId,
        Marketplace? targetMarketplace = null,
        int take = 500,
        CancellationToken cancellationToken = default);

    Task ReplaceForTargetAsync(
        Guid workspaceUserId,
        Marketplace targetMarketplace,
        IReadOnlyCollection<SeoTransferTask> tasks,
        CancellationToken cancellationToken = default);

    Task<int> MarkQueuedAsPublishedAsync(
        Guid workspaceUserId,
        Marketplace targetMarketplace,
        int maxCount,
        CancellationToken cancellationToken = default);
}
