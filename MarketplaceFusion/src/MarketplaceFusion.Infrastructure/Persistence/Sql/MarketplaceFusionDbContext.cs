using MarketplaceFusion.Infrastructure.Persistence.Sql.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class MarketplaceFusionDbContext : DbContext
{
    public MarketplaceFusionDbContext(DbContextOptions<MarketplaceFusionDbContext> options) : base(options)
    {
    }

    public DbSet<DbCanonicalProduct> CanonicalProducts => Set<DbCanonicalProduct>();
    public DbSet<DbProductAlias> ProductAliases => Set<DbProductAlias>();
    public DbSet<DbUnresolvedOrderLine> UnresolvedOrderLines => Set<DbUnresolvedOrderLine>();
    public DbSet<DbWorkspaceUser> WorkspaceUsers => Set<DbWorkspaceUser>();
    public DbSet<DbMarketplaceConnection> MarketplaceConnections => Set<DbMarketplaceConnection>();
    public DbSet<DbMarketplaceApiProduct> MarketplaceApiProducts => Set<DbMarketplaceApiProduct>();
    public DbSet<DbMarketplaceApiVariant> MarketplaceApiVariants => Set<DbMarketplaceApiVariant>();
    public DbSet<DbErpOrder> ErpOrders => Set<DbErpOrder>();
    public DbSet<DbErpOrderLine> ErpOrderLines => Set<DbErpOrderLine>();
    public DbSet<DbErpConnection> ErpConnections => Set<DbErpConnection>();
    public DbSet<DbErpTransferLog> ErpTransferLogs => Set<DbErpTransferLog>();
    public DbSet<DbSeoDraft> SeoDrafts => Set<DbSeoDraft>();
    public DbSet<DbSeoRankObservation> SeoRankObservations => Set<DbSeoRankObservation>();
    public DbSet<DbSeoTransferTask> SeoTransferTasks => Set<DbSeoTransferTask>();
    public DbSet<DbAuthUser> AuthUsers => Set<DbAuthUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DbCanonicalProduct>(entity =>
        {
            entity.ToTable("CanonicalProducts");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CanonicalSku).HasMaxLength(120);
            entity.Property(x => x.DisplayName).HasMaxLength(400);
            entity.Property(x => x.Brand).HasMaxLength(120);
            entity.Property(x => x.ModelCode).HasMaxLength(120);
            entity.Property(x => x.PreferredBarcode).HasMaxLength(120);
            entity.HasIndex(x => x.CanonicalSku);
            entity.HasMany(x => x.Aliases)
                .WithOne(x => x.CanonicalProduct)
                .HasForeignKey(x => x.CanonicalProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DbProductAlias>(entity =>
        {
            entity.ToTable("ProductAliases");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Marketplace).HasMaxLength(60);
            entity.Property(x => x.ExternalProductId).HasMaxLength(200);
            entity.Property(x => x.ParentExternalProductId).HasMaxLength(200);
            entity.Property(x => x.VariantId).HasMaxLength(200);
            entity.Property(x => x.SellerSku).HasMaxLength(200);
            entity.Property(x => x.Barcode).HasMaxLength(120);
            entity.Property(x => x.CategoryName).HasMaxLength(200);
            entity.HasIndex(x => new { x.Marketplace, x.ExternalProductId });
        });

        modelBuilder.Entity<DbUnresolvedOrderLine>(entity =>
        {
            entity.ToTable("UnresolvedOrderLines");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.OrderNumber).HasMaxLength(120);
            entity.Property(x => x.ExternalLineId).HasMaxLength(120);
            entity.Property(x => x.Reason).HasMaxLength(400);
            entity.Property(x => x.ProductTitle).HasMaxLength(400);
            entity.Property(x => x.Barcode).HasMaxLength(120);
            entity.Property(x => x.SellerSku).HasMaxLength(200);
            entity.HasIndex(x => new { x.OrderNumber, x.ExternalLineId }).IsUnique();
        });

        modelBuilder.Entity<DbWorkspaceUser>(entity =>
        {
            entity.ToTable("WorkspaceUsers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.DisplayName).HasMaxLength(140);
            entity.Property(x => x.CompanyName).HasMaxLength(200);
            entity.Property(x => x.ContactEmail).HasMaxLength(200);
            entity.HasIndex(x => x.IsActive);
        });

        modelBuilder.Entity<DbMarketplaceConnection>(entity =>
        {
            entity.ToTable("MarketplaceConnections");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Marketplace).HasMaxLength(60);
            entity.Property(x => x.ApiKey).HasMaxLength(400);
            entity.Property(x => x.ApiSecret).HasMaxLength(400);
            entity.Property(x => x.SellerCode).HasMaxLength(120);
            entity.Property(x => x.StoreName).HasMaxLength(180);
            entity.HasIndex(x => new { x.WorkspaceUserId, x.Marketplace }).IsUnique();
        });

        modelBuilder.Entity<DbMarketplaceApiProduct>(entity =>
        {
            entity.ToTable("MarketplaceApiProducts");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Marketplace).HasMaxLength(60);
            entity.Property(x => x.ExternalProductId).HasMaxLength(200);
            entity.Property(x => x.Title).HasMaxLength(400);
            entity.Property(x => x.CategoryName).HasMaxLength(200);
            entity.Property(x => x.Brand).HasMaxLength(120);
            entity.Property(x => x.ModelCode).HasMaxLength(120);
            entity.HasIndex(x => new { x.WorkspaceUserId, x.Marketplace, x.ExternalProductId }).IsUnique();
            entity.HasMany(x => x.Variants)
                .WithOne(x => x.MarketplaceApiProduct)
                .HasForeignKey(x => x.MarketplaceApiProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DbMarketplaceApiVariant>(entity =>
        {
            entity.ToTable("MarketplaceApiVariants");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.VariantId).HasMaxLength(200);
            entity.Property(x => x.ExternalProductId).HasMaxLength(200);
            entity.Property(x => x.SellerSku).HasMaxLength(200);
            entity.Property(x => x.Barcode).HasMaxLength(120);
            entity.Property(x => x.Color).HasMaxLength(80);
            entity.Property(x => x.Size).HasMaxLength(80);
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.HasIndex(x => new { x.MarketplaceApiProductId, x.VariantId }).IsUnique();
        });

        modelBuilder.Entity<DbErpOrder>(entity =>
        {
            entity.ToTable("ErpOrders");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ExternalOrderNumber).HasMaxLength(120);
            entity.Property(x => x.CustomerFullName).HasMaxLength(240);
            entity.HasIndex(x => x.ExternalOrderNumber);
            entity.HasMany(x => x.Lines)
                .WithOne(x => x.ErpOrder)
                .HasForeignKey(x => x.ErpOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DbErpOrderLine>(entity =>
        {
            entity.ToTable("ErpOrderLines");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CanonicalSku).HasMaxLength(120);
            entity.Property(x => x.Description).HasMaxLength(400);
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
        });

        modelBuilder.Entity<DbErpConnection>(entity =>
        {
            entity.ToTable("ErpConnections");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SystemKey).HasMaxLength(80);
            entity.Property(x => x.ApiKey).HasMaxLength(400);
            entity.Property(x => x.ApiSecret).HasMaxLength(400);
            entity.Property(x => x.CompanyCode).HasMaxLength(120);
            entity.Property(x => x.DisplayName).HasMaxLength(180);
            entity.HasIndex(x => new { x.WorkspaceUserId, x.SystemKey }).IsUnique();
        });

        modelBuilder.Entity<DbErpTransferLog>(entity =>
        {
            entity.ToTable("ErpTransferLogs");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SystemKey).HasMaxLength(80);
            entity.Property(x => x.OperationType).HasMaxLength(80);
            entity.Property(x => x.ReferenceNumber).HasMaxLength(120);
            entity.Property(x => x.Message).HasMaxLength(800);
            entity.HasIndex(x => new { x.WorkspaceUserId, x.CreatedAtUtc });
        });

        modelBuilder.Entity<DbSeoDraft>(entity =>
        {
            entity.ToTable("SeoDrafts");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TargetMarketplace).HasMaxLength(60);
            entity.Property(x => x.SourceLabel).HasMaxLength(80);
            entity.Property(x => x.SourceMarketplace).HasMaxLength(60);
            entity.Property(x => x.SourceProductId).HasMaxLength(200);
            entity.Property(x => x.SourceVariantId).HasMaxLength(200);
            entity.Property(x => x.GeneratedTitle).HasMaxLength(400);
            entity.Property(x => x.GeneratedDescription).HasColumnType("nvarchar(max)");
            entity.Property(x => x.Status).HasMaxLength(40);
            entity.HasIndex(x => new { x.WorkspaceUserId, x.TargetMarketplace, x.UpdatedAtUtc });
            entity.HasIndex(x => new { x.WorkspaceUserId, x.SourceLabel, x.SourceMarketplace, x.TargetMarketplace });
        });

        modelBuilder.Entity<DbSeoRankObservation>(entity =>
        {
            entity.ToTable("SeoRankObservations");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Marketplace).HasMaxLength(60);
            entity.Property(x => x.Keyword).HasMaxLength(300);
            entity.Property(x => x.SourceProductId).HasMaxLength(200);
            entity.Property(x => x.SourceVariantId).HasMaxLength(200);
            entity.Property(x => x.Revenue).HasPrecision(18, 2);
            entity.Property(x => x.AdSpend).HasPrecision(18, 2);
            entity.Property(x => x.Note).HasMaxLength(600);
            entity.HasIndex(x => new { x.WorkspaceUserId, x.Marketplace, x.ObservedAtUtc });
            entity.HasIndex(x => new { x.WorkspaceUserId, x.Keyword, x.ObservedAtUtc });
        });

        modelBuilder.Entity<DbSeoTransferTask>(entity =>
        {
            entity.ToTable("SeoTransferTasks");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TargetMarketplace).HasMaxLength(60);
            entity.Property(x => x.SourceLabel).HasMaxLength(80);
            entity.Property(x => x.SourceMarketplace).HasMaxLength(60);
            entity.Property(x => x.SourceProductId).HasMaxLength(200);
            entity.Property(x => x.SourceVariantId).HasMaxLength(200);
            entity.Property(x => x.Title).HasMaxLength(400);
            entity.Property(x => x.Description).HasColumnType("nvarchar(max)");
            entity.Property(x => x.DecisionStatus).HasMaxLength(30);
            entity.Property(x => x.DecisionReason).HasMaxLength(500);
            entity.HasIndex(x => new { x.WorkspaceUserId, x.TargetMarketplace, x.DecisionStatus });
            entity.HasIndex(x => new { x.WorkspaceUserId, x.UpdatedAtUtc });
        });

        modelBuilder.Entity<DbAuthUser>(entity =>
        {
            entity.ToTable("AuthUsers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Username).HasMaxLength(120);
            entity.Property(x => x.DisplayName).HasMaxLength(180);
            entity.Property(x => x.PasswordHash).HasMaxLength(200);
            entity.Property(x => x.PasswordSalt).HasMaxLength(200);
            entity.Property(x => x.Role).HasMaxLength(80);
            entity.HasIndex(x => x.Username).IsUnique();
        });
    }
}
