using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class EfMarketplaceApiProductRepository : IMarketplaceApiProductRepository
{
    private readonly MarketplaceFusionDbContext _dbContext;

    public EfMarketplaceApiProductRepository(MarketplaceFusionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<MarketplaceApiProduct>> GetAsync(Guid workspaceUserId, Marketplace marketplace, CancellationToken cancellationToken = default)
    {
        var items = await _dbContext.MarketplaceApiProducts
            .AsNoTracking()
            .Include(x => x.Variants)
            .Where(x => x.WorkspaceUserId == workspaceUserId && x.Marketplace == marketplace.ToString())
            .ToListAsync(cancellationToken);

        return items.Select(x => x.ToDomain()).ToList();
    }

    public async Task ReplaceAsync(
        Guid workspaceUserId,
        Marketplace marketplace,
        IReadOnlyCollection<MarketplaceApiProduct> products,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.MarketplaceApiProducts
            .Include(x => x.Variants)
            .Where(x => x.WorkspaceUserId == workspaceUserId && x.Marketplace == marketplace.ToString())
            .ToListAsync(cancellationToken);

        _dbContext.MarketplaceApiProducts.RemoveRange(existing);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var mapped = products.Select(x => x.ToDb()).ToList();
        await _dbContext.MarketplaceApiProducts.AddRangeAsync(mapped, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateVariantAsync(
        Guid workspaceUserId,
        Marketplace marketplace,
        string externalProductId,
        string variantId,
        string? barcode,
        int stock,
        decimal price,
        CancellationToken cancellationToken = default)
    {
        var product = await _dbContext.MarketplaceApiProducts
            .Include(x => x.Variants)
            .FirstOrDefaultAsync(
                x => x.WorkspaceUserId == workspaceUserId &&
                     x.Marketplace == marketplace.ToString() &&
                     x.ExternalProductId == externalProductId,
                cancellationToken);

        if (product is null)
        {
            return false;
        }

        var variant = product.Variants.FirstOrDefault(x => x.VariantId == variantId);
        if (variant is null)
        {
            return false;
        }

        variant.Barcode = string.IsNullOrWhiteSpace(barcode) ? null : barcode.Trim();
        variant.Stock = stock;
        variant.Price = price;
        product.LastPulledAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
