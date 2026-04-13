using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Services;

public sealed class ErpConnectionService
{
    private readonly IWorkspaceUserRepository _workspaceRepository;
    private readonly IErpConnectionRepository _connectionRepository;
    private readonly IEnumerable<IErpSystemAdapter> _erpAdapters;

    public ErpConnectionService(
        IWorkspaceUserRepository workspaceRepository,
        IErpConnectionRepository connectionRepository,
        IEnumerable<IErpSystemAdapter> erpAdapters)
    {
        _workspaceRepository = workspaceRepository;
        _connectionRepository = connectionRepository;
        _erpAdapters = erpAdapters;
    }

    public IReadOnlyList<ErpSystemDescriptor> GetSystems()
    {
        return _erpAdapters
            .Select(x => new ErpSystemDescriptor
            {
                SystemKey = x.SystemKey,
                DisplayName = x.DisplayName
            })
            .OrderBy(x => x.DisplayName)
            .ToList();
    }

    public async Task<List<ErpConnection>> GetActiveUserConnectionsAsync(CancellationToken cancellationToken = default)
    {
        var user = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (user is null)
        {
            return [];
        }

        return await _connectionRepository.GetByWorkspaceAsync(user.Id, cancellationToken);
    }

    public async Task<bool> SaveActiveConnectionAsync(
        string systemKey,
        ErpConnectionInput input,
        CancellationToken cancellationToken = default)
    {
        var user = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (user is null)
        {
            return false;
        }

        var key = systemKey.Trim();
        var existing = await _connectionRepository.GetAsync(user.Id, key, cancellationToken);
        var connection = existing ?? new ErpConnection
        {
            WorkspaceUserId = user.Id,
            SystemKey = key
        };

        connection.ApiKey = input.ApiKey.Trim();
        connection.ApiSecret = input.ApiSecret.Trim();
        connection.CompanyCode = input.CompanyCode.Trim();
        connection.DisplayName = string.IsNullOrWhiteSpace(input.DisplayName) ? key : input.DisplayName.Trim();
        connection.UpdatedAtUtc = DateTime.UtcNow;

        await _connectionRepository.UpsertAsync(connection, cancellationToken);
        return true;
    }
}
