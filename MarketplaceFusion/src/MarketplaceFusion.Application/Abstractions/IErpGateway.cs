using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Abstractions;

public interface IErpGateway
{
    Task PushOrderAsync(ErpOrder order, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ErpOrder>> GetPushedOrdersAsync(CancellationToken cancellationToken = default);
}
