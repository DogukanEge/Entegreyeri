using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Matching;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfUnresolvedQueueRepository : IUnresolvedQueueRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfUnresolvedQueueRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task EnqueueAsync(UnresolvedOrderLine line, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.UnresolvedOrderLines.FirstOrDefaultAsync(
            x => x.OrderNumber == line.OrderNumber && x.ExternalLineId == line.ExternalLineId,
            cancellationToken);

        if (existing is not null)
        {
            existing.Reason = line.Reason;
            existing.ProductTitle = line.ProductTitle;
            existing.Barcode = line.Barcode;
            existing.SellerSku = line.SellerSku;
            existing.IsResolved = false;
            existing.ResolvedAtUtc = null;
            existing.MappedCanonicalProductId = null;
        }
        else
        {
            await _dbContext.UnresolvedOrderLines.AddAsync(line.ToDb(), cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<UnresolvedOrderLine>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.UnresolvedOrderLines
            .AsNoTracking()
            .Where(x => !x.IsResolved)
            .OrderBy(x => x.OrderNumber)
            .ThenBy(x => x.ExternalLineId)
            .ToListAsync(cancellationToken);

        return items.Select(x => x.ToDomain()).ToList();
    }

    public async Task ResolveAsync(string orderNumber, string externalLineId, CanonicalProduct mappedProduct, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.UnresolvedOrderLines.FirstOrDefaultAsync(
            x => x.OrderNumber == orderNumber && x.ExternalLineId == externalLineId,
            cancellationToken);

        if (existing is null)
        {
            return;
        }

        existing.IsResolved = true;
        existing.MappedCanonicalProductId = mappedProduct.Id;
        existing.ResolvedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
