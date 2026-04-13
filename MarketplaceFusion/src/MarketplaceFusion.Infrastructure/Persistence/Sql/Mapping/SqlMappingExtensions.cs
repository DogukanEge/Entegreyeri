using System.Text.Json;
using MarketplaceFusion.Application.Models;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using MarketplaceFusion.Domain.Matching;
using MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Mapping;

internal static class SqlMappingExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static CanonicalProduct ToDomain(this DbCanonicalProduct db)
    {
        var product = new CanonicalProduct
        {
            Id = db.Id,
            CanonicalSku = db.CanonicalSku,
            DisplayName = db.DisplayName,
            Brand = db.Brand,
            ModelCode = db.ModelCode,
            PreferredBarcode = db.PreferredBarcode
        };

        foreach (var alias in db.Aliases)
        {
            product.Aliases.Add(alias.ToDomain());
        }

        return product;
    }

    public static ProductAlias ToDomain(this DbProductAlias db)
    {
        return new ProductAlias
        {
            Marketplace = Enum.Parse<Marketplace>(db.Marketplace, ignoreCase: true),
            ExternalProductId = db.ExternalProductId,
            ParentExternalProductId = db.ParentExternalProductId,
            VariantId = db.VariantId,
            SellerSku = db.SellerSku,
            Barcode = db.Barcode,
            CategoryName = db.CategoryName,
            RawTitle = db.RawTitle
        };
    }

    public static DbCanonicalProduct ToDb(this CanonicalProduct domain)
    {
        return new DbCanonicalProduct
        {
            Id = domain.Id,
            CanonicalSku = domain.CanonicalSku,
            DisplayName = domain.DisplayName,
            Brand = domain.Brand,
            ModelCode = domain.ModelCode,
            PreferredBarcode = domain.PreferredBarcode,
            Aliases = domain.Aliases.Select(x => x.ToDb(domain.Id)).ToList()
        };
    }

    public static DbProductAlias ToDb(this ProductAlias domain, Guid canonicalProductId)
    {
        return new DbProductAlias
        {
            CanonicalProductId = canonicalProductId,
            Marketplace = domain.Marketplace.ToString(),
            ExternalProductId = domain.ExternalProductId,
            ParentExternalProductId = domain.ParentExternalProductId,
            VariantId = domain.VariantId,
            SellerSku = domain.SellerSku,
            Barcode = domain.Barcode,
            CategoryName = domain.CategoryName,
            RawTitle = domain.RawTitle
        };
    }

    public static UnresolvedOrderLine ToDomain(this DbUnresolvedOrderLine db)
    {
        return new UnresolvedOrderLine
        {
            OrderNumber = db.OrderNumber,
            ExternalLineId = db.ExternalLineId,
            Reason = db.Reason,
            ProductTitle = db.ProductTitle,
            Barcode = db.Barcode,
            SellerSku = db.SellerSku
        };
    }

    public static DbUnresolvedOrderLine ToDb(this UnresolvedOrderLine domain)
    {
        return new DbUnresolvedOrderLine
        {
            OrderNumber = domain.OrderNumber,
            ExternalLineId = domain.ExternalLineId,
            Reason = domain.Reason,
            ProductTitle = domain.ProductTitle,
            Barcode = domain.Barcode,
            SellerSku = domain.SellerSku,
            IsResolved = false
        };
    }

    public static WorkspaceUser ToDomain(this DbWorkspaceUser db)
    {
        return new WorkspaceUser
        {
            Id = db.Id,
            DisplayName = db.DisplayName,
            CompanyName = db.CompanyName,
            ContactEmail = db.ContactEmail,
            CreatedAtUtc = db.CreatedAtUtc
        };
    }

    public static DbWorkspaceUser ToDb(this WorkspaceUser domain, bool isActive = false)
    {
        return new DbWorkspaceUser
        {
            Id = domain.Id,
            DisplayName = domain.DisplayName,
            CompanyName = domain.CompanyName,
            ContactEmail = domain.ContactEmail,
            CreatedAtUtc = domain.CreatedAtUtc,
            IsActive = isActive
        };
    }

    public static MarketplaceConnection ToDomain(this DbMarketplaceConnection db)
    {
        return new MarketplaceConnection
        {
            WorkspaceUserId = db.WorkspaceUserId,
            Marketplace = Enum.Parse<Marketplace>(db.Marketplace, ignoreCase: true),
            ApiKey = db.ApiKey,
            ApiSecret = db.ApiSecret,
            SellerCode = db.SellerCode,
            StoreName = db.StoreName,
            UpdatedAtUtc = db.UpdatedAtUtc
        };
    }

    public static MarketplaceApiProduct ToDomain(this DbMarketplaceApiProduct db)
    {
        var product = new MarketplaceApiProduct
        {
            WorkspaceUserId = db.WorkspaceUserId,
            Marketplace = Enum.Parse<Marketplace>(db.Marketplace, ignoreCase: true),
            ExternalProductId = db.ExternalProductId,
            Title = db.Title,
            CategoryName = db.CategoryName,
            Brand = db.Brand,
            ModelCode = db.ModelCode,
            LastPulledAtUtc = db.LastPulledAtUtc
        };

        foreach (var variant in db.Variants)
        {
            product.Variants.Add(new MarketplaceApiVariant
            {
                VariantId = variant.VariantId,
                ExternalProductId = variant.ExternalProductId,
                SellerSku = variant.SellerSku,
                Barcode = variant.Barcode,
                Color = variant.Color,
                Size = variant.Size,
                Stock = variant.Stock,
                Price = variant.Price
            });
        }

        return product;
    }

    public static DbMarketplaceApiProduct ToDb(this MarketplaceApiProduct domain)
    {
        return new DbMarketplaceApiProduct
        {
            WorkspaceUserId = domain.WorkspaceUserId,
            Marketplace = domain.Marketplace.ToString(),
            ExternalProductId = domain.ExternalProductId,
            Title = domain.Title,
            CategoryName = domain.CategoryName,
            Brand = domain.Brand,
            ModelCode = domain.ModelCode,
            LastPulledAtUtc = domain.LastPulledAtUtc,
            Variants = domain.Variants.Select(v => new DbMarketplaceApiVariant
            {
                VariantId = v.VariantId,
                ExternalProductId = v.ExternalProductId,
                SellerSku = v.SellerSku,
                Barcode = v.Barcode,
                Color = v.Color,
                Size = v.Size,
                Stock = v.Stock,
                Price = v.Price
            }).ToList()
        };
    }

    public static SeoDraft ToDomain(this DbSeoDraft db)
    {
        var issues = string.IsNullOrWhiteSpace(db.IssuesJson)
            ? []
            : JsonSerializer.Deserialize<List<SeoIssue>>(db.IssuesJson, JsonOptions) ?? [];

        return new SeoDraft
        {
            Id = db.Id,
            WorkspaceUserId = db.WorkspaceUserId,
            TargetMarketplace = Enum.Parse<Marketplace>(db.TargetMarketplace, ignoreCase: true),
            SourceLabel = db.SourceLabel,
            SourceMarketplace = db.SourceMarketplace,
            SourceProductId = db.SourceProductId,
            SourceVariantId = db.SourceVariantId,
            GeneratedTitle = db.GeneratedTitle,
            GeneratedDescription = db.GeneratedDescription,
            SeoScore = db.SeoScore,
            Status = db.Status,
            Issues = issues,
            CreatedAtUtc = db.CreatedAtUtc,
            UpdatedAtUtc = db.UpdatedAtUtc
        };
    }

    public static DbSeoDraft ToDb(this SeoDraft domain)
    {
        return new DbSeoDraft
        {
            Id = domain.Id,
            WorkspaceUserId = domain.WorkspaceUserId,
            TargetMarketplace = domain.TargetMarketplace.ToString(),
            SourceLabel = domain.SourceLabel ?? string.Empty,
            SourceMarketplace = domain.SourceMarketplace,
            SourceProductId = domain.SourceProductId,
            SourceVariantId = domain.SourceVariantId,
            GeneratedTitle = domain.GeneratedTitle,
            GeneratedDescription = domain.GeneratedDescription,
            SeoScore = domain.SeoScore,
            Status = domain.Status,
            IssuesJson = JsonSerializer.Serialize(domain.Issues, JsonOptions),
            CreatedAtUtc = domain.CreatedAtUtc,
            UpdatedAtUtc = domain.UpdatedAtUtc
        };
    }

    public static SeoRankObservation ToDomain(this DbSeoRankObservation db)
    {
        return new SeoRankObservation
        {
            Id = db.Id,
            WorkspaceUserId = db.WorkspaceUserId,
            Marketplace = Enum.Parse<Marketplace>(db.Marketplace, ignoreCase: true),
            Keyword = db.Keyword,
            SourceProductId = db.SourceProductId,
            SourceVariantId = db.SourceVariantId,
            ObservedRank = db.ObservedRank,
            Impressions = db.Impressions,
            Clicks = db.Clicks,
            Orders = db.Orders,
            Revenue = db.Revenue,
            AdSpend = db.AdSpend,
            ObservedAtUtc = db.ObservedAtUtc,
            Note = db.Note
        };
    }

    public static DbSeoRankObservation ToDb(this SeoRankObservation domain)
    {
        return new DbSeoRankObservation
        {
            Id = domain.Id,
            WorkspaceUserId = domain.WorkspaceUserId,
            Marketplace = domain.Marketplace.ToString(),
            Keyword = domain.Keyword,
            SourceProductId = domain.SourceProductId,
            SourceVariantId = domain.SourceVariantId,
            ObservedRank = domain.ObservedRank,
            Impressions = domain.Impressions,
            Clicks = domain.Clicks,
            Orders = domain.Orders,
            Revenue = domain.Revenue,
            AdSpend = domain.AdSpend,
            ObservedAtUtc = domain.ObservedAtUtc,
            Note = domain.Note
        };
    }

    public static SeoTransferTask ToDomain(this DbSeoTransferTask db)
    {
        return new SeoTransferTask
        {
            Id = db.Id,
            WorkspaceUserId = db.WorkspaceUserId,
            TargetMarketplace = Enum.Parse<Marketplace>(db.TargetMarketplace, ignoreCase: true),
            SourceLabel = db.SourceLabel,
            SourceMarketplace = db.SourceMarketplace,
            SourceProductId = db.SourceProductId,
            SourceVariantId = db.SourceVariantId,
            Title = db.Title,
            Description = db.Description,
            SeoScore = db.SeoScore,
            DecisionStatus = db.DecisionStatus,
            DecisionReason = db.DecisionReason,
            CreatedAtUtc = db.CreatedAtUtc,
            UpdatedAtUtc = db.UpdatedAtUtc
        };
    }

    public static DbSeoTransferTask ToDb(this SeoTransferTask domain)
    {
        return new DbSeoTransferTask
        {
            Id = domain.Id,
            WorkspaceUserId = domain.WorkspaceUserId,
            TargetMarketplace = domain.TargetMarketplace.ToString(),
            SourceLabel = domain.SourceLabel,
            SourceMarketplace = domain.SourceMarketplace,
            SourceProductId = domain.SourceProductId,
            SourceVariantId = domain.SourceVariantId,
            Title = domain.Title,
            Description = domain.Description,
            SeoScore = domain.SeoScore,
            DecisionStatus = domain.DecisionStatus,
            DecisionReason = domain.DecisionReason,
            CreatedAtUtc = domain.CreatedAtUtc,
            UpdatedAtUtc = domain.UpdatedAtUtc
        };
    }

    public static ErpOrder ToDomain(this DbErpOrder db)
    {
        return new ErpOrder
        {
            ExternalOrderNumber = db.ExternalOrderNumber,
            CustomerFullName = db.CustomerFullName,
            OrderedAtUtc = db.OrderedAtUtc,
            Lines = db.Lines.Select(l => new ErpOrderLine
            {
                CanonicalProductId = l.CanonicalProductId,
                CanonicalSku = l.CanonicalSku,
                Description = l.Description,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice
            }).ToList()
        };
    }

    public static DbErpOrder ToDb(this ErpOrder domain)
    {
        return new DbErpOrder
        {
            ExternalOrderNumber = domain.ExternalOrderNumber,
            CustomerFullName = domain.CustomerFullName,
            OrderedAtUtc = domain.OrderedAtUtc,
            PushedAtUtc = DateTime.UtcNow,
            Lines = domain.Lines.Select(l => new DbErpOrderLine
            {
                CanonicalProductId = l.CanonicalProductId,
                CanonicalSku = l.CanonicalSku,
                Description = l.Description,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice
            }).ToList()
        };
    }

    public static AuthUserRecord ToModel(this DbAuthUser db)
    {
        return new AuthUserRecord
        {
            Id = db.Id,
            Username = db.Username,
            DisplayName = db.DisplayName,
            PasswordHash = db.PasswordHash,
            PasswordSalt = db.PasswordSalt,
            Role = db.Role,
            IsActive = db.IsActive,
            CreatedAtUtc = db.CreatedAtUtc
        };
    }

    public static DbAuthUser ToDb(this AuthUserRecord model)
    {
        return new DbAuthUser
        {
            Id = model.Id,
            Username = model.Username,
            DisplayName = model.DisplayName,
            PasswordHash = model.PasswordHash,
            PasswordSalt = model.PasswordSalt,
            Role = model.Role,
            IsActive = model.IsActive,
            CreatedAtUtc = model.CreatedAtUtc
        };
    }
}
