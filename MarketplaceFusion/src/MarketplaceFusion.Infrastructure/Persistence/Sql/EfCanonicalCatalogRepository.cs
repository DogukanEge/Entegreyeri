using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfCanonicalCatalogRepository : ICanonicalCatalogRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfCanonicalCatalogRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<CanonicalProduct>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.CanonicalProducts
            .AsNoTracking()
            .Include(x => x.Aliases)
            .ToListAsync(cancellationToken);

        return items.Select(x => x.ToDomain()).ToList();
    }

    public async Task<CanonicalProduct?> FindByAliasAsync(Marketplace marketplace, string externalProductId, CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.CanonicalProducts
            .AsNoTracking()
            .Include(x => x.Aliases)
            .FirstOrDefaultAsync(
                x => x.Aliases.Any(a => a.Marketplace == marketplace.ToString() && a.ExternalProductId == externalProductId),
                cancellationToken);

        return item?.ToDomain();
    }

    public async Task AddAsync(CanonicalProduct product, CancellationToken cancellationToken = default)
    {
        await _dbContext.CanonicalProducts.AddAsync(product.ToDb(), cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(CanonicalProduct product, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.CanonicalProducts
            .Include(x => x.Aliases)
            .FirstOrDefaultAsync(x => x.Id == product.Id, cancellationToken);

        if (existing is null)
        {
            await _dbContext.CanonicalProducts.AddAsync(product.ToDb(), cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return;
        }

        existing.CanonicalSku = product.CanonicalSku;
        existing.DisplayName = product.DisplayName;
        existing.Brand = product.Brand;
        existing.ModelCode = product.ModelCode;
        existing.PreferredBarcode = product.PreferredBarcode;

        _dbContext.ProductAliases.RemoveRange(existing.Aliases);
        existing.Aliases = product.Aliases.Select(a => a.ToDb(existing.Id)).ToList();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.CanonicalProducts.CountAsync(cancellationToken);
    }
}
