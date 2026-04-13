using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfErpGateway : IErpGateway
{
    private readonly MarketplaceFusionDbContext _dbContext;
    private readonly IWorkspaceUserRepository _workspaceRepository;
    private readonly IErpConnectionRepository _erpConnectionRepository;
    private readonly IErpTransferLogRepository _transferLogRepository;
    private readonly IEnumerable<IErpSystemAdapter> _erpAdapters;

    public EfErpGateway(
        MarketplaceFusionDbContext dbContext,
        IWorkspaceUserRepository workspaceRepository,
        IErpConnectionRepository erpConnectionRepository,
        IErpTransferLogRepository transferLogRepository,
        IEnumerable<IErpSystemAdapter> erpAdapters)
    {
        _dbContext = dbContext;
        _workspaceRepository = workspaceRepository;
        _erpConnectionRepository = erpConnectionRepository;
        _transferLogRepository = transferLogRepository;
        _erpAdapters = erpAdapters;
    }

    public async Task PushOrderAsync(ErpOrder order, CancellationToken cancellationToken = default)
    {
        await _dbContext.ErpOrders.AddAsync(order.ToDb(), cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await DispatchOrderToConfiguredSystemsAsync(order, cancellationToken);
    }

    public async Task<IReadOnlyList<ErpOrder>> GetPushedOrdersAsync(CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.ErpOrders
            .AsNoTracking()
            .Include(x => x.Lines)
            .OrderByDescending(x => x.PushedAtUtc)
            .ToListAsync(cancellationToken);

        return items.Select(x => x.ToDomain()).ToList();
    }

    private async Task DispatchOrderToConfiguredSystemsAsync(ErpOrder order, CancellationToken cancellationToken)
    {
        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return;
        }

        var connections = (await _erpConnectionRepository.GetByWorkspaceAsync(activeUser.Id, cancellationToken))
            .Where(x => x.IsConfigured)
            .ToList();

        if (connections.Count == 0)
        {
            return;
        }

        var adapterMap = _erpAdapters.ToDictionary(x => x.SystemKey, StringComparer.OrdinalIgnoreCase);

        foreach (var connection in connections)
        {
            if (!adapterMap.TryGetValue(connection.SystemKey, out var adapter))
            {
                await _transferLogRepository.AddAsync(new ErpTransferLog
                {
                    WorkspaceUserId = activeUser.Id,
                    SystemKey = connection.SystemKey,
                    OperationType = "OrderTransfer",
                    ReferenceNumber = order.ExternalOrderNumber,
                    Success = false,
                    Message = "Adapter bulunamadi."
                }, cancellationToken);

                continue;
            }

            Application.Models.ErpAdapterCallResult result;
            try
            {
                result = await adapter.PushOrderAsync(order, connection, cancellationToken);
            }
            catch (Exception ex)
            {
                result = Application.Models.ErpAdapterCallResult.Fail($"Adapter exception: {ex.Message}");
            }

            await _transferLogRepository.AddAsync(new ErpTransferLog
            {
                WorkspaceUserId = activeUser.Id,
                SystemKey = connection.SystemKey,
                OperationType = "OrderTransfer",
                ReferenceNumber = order.ExternalOrderNumber,
                Success = result.Success,
                Message = result.Message
            }, cancellationToken);
        }
    }
}
