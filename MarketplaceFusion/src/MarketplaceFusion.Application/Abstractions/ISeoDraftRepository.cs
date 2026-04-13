using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Abstractions;

public interface ISeoDraftRepository
{
    Task<List<SeoDraft>> GetByWorkspaceAsync(Guid workspaceUserId, CancellationToken cancellationToken = default);

    Task ReplaceScopeAsync(
        Guid workspaceUserId,
        string sourceLabel,
        string? sourceMarketplace,
        Marketplace targetMarketplace,
        IReadOnlyCollection<SeoDraft> drafts,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateStatusAsync(
        Guid workspaceUserId,
        Guid draftId,
        string status,
        CancellationToken cancellationToken = default);
}
