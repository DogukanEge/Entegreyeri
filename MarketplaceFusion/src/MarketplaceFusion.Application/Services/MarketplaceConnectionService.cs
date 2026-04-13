using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Application.Services;

public sealed class MarketplaceConnectionService
{
    private readonly IWorkspaceUserRepository _workspaceRepository;
    private readonly IMarketplaceConnectionRepository _connectionRepository;

    public MarketplaceConnectionService(
        IWorkspaceUserRepository workspaceRepository,
        IMarketplaceConnectionRepository connectionRepository)
    {
        _workspaceRepository = workspaceRepository;
        _connectionRepository = connectionRepository;
    }

    public async Task<(WorkspaceUser? User, MarketplaceConnection? Connection)> GetActiveConnectionAsync(
        Marketplace marketplace,
        CancellationToken cancellationToken = default)
    {
        var user = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (user is null)
        {
            return (null, null);
        }

        var connection = await _connectionRepository.GetAsync(user.Id, marketplace, cancellationToken);
        return (user, connection);
    }

    public async Task<List<MarketplaceConnection>> GetActiveUserConnectionsAsync(CancellationToken cancellationToken = default)
    {
        var user = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (user is null)
        {
            return [];
        }

        return await _connectionRepository.GetByWorkspaceAsync(user.Id, cancellationToken);
    }

    public async Task<bool> SaveActiveConnectionAsync(
        Marketplace marketplace,
        MarketplaceConnectionInput input,
        CancellationToken cancellationToken = default)
    {
        var user = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (user is null)
        {
            return false;
        }

        var existing = await _connectionRepository.GetAsync(user.Id, marketplace, cancellationToken);
        var connection = existing ?? new MarketplaceConnection
        {
            WorkspaceUserId = user.Id,
            Marketplace = marketplace
        };

        connection.ApiKey = input.ApiKey.Trim();
        connection.ApiSecret = input.ApiSecret.Trim();
        connection.SellerCode = input.SellerCode.Trim();
        connection.StoreName = string.IsNullOrWhiteSpace(input.StoreName) ? null : input.StoreName.Trim();
        connection.UpdatedAtUtc = DateTime.UtcNow;

        await _connectionRepository.UpsertAsync(connection, cancellationToken);
        return true;
    }
}
