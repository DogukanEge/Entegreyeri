using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarketplaceFusion.Infrastructure.Persistence.Sql;

public sealed class SqlDatabaseInitializer
{
    private readonly MarketplaceFusionDbContext _dbContext;
    private readonly IWorkspaceUserRepository _workspaceUserRepository;
    private readonly AuthService _authService;

    public SqlDatabaseInitializer(
        MarketplaceFusionDbContext dbContext,
        IWorkspaceUserRepository workspaceUserRepository,
        AuthService authService)
    {
        _dbContext = dbContext;
        _workspaceUserRepository = workspaceUserRepository;
        _authService = authService;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);
        await EnsureIncrementalSchemaAsync(cancellationToken);

        var workspaces = await _workspaceUserRepository.GetAllAsync(cancellationToken);
        if (workspaces.Count == 0)
        {
            await _workspaceUserRepository.CreateAsync(new WorkspaceUser
            {
                DisplayName = "Demo Workspace",
                CompanyName = "Fusion Labs",
                ContactEmail = "demo@fusion.local",
                CreatedAtUtc = DateTime.UtcNow
            }, cancellationToken);
        }
        else
        {
            var activeExists = await _dbContext.WorkspaceUsers.AnyAsync(x => x.IsActive, cancellationToken);
            if (!activeExists)
            {
                await _workspaceUserRepository.SetActiveAsync(workspaces[0].Id, cancellationToken);
            }
        }

        await _authService.EnsureDefaultAdminAsync(cancellationToken);
    }

    private async Task EnsureIncrementalSchemaAsync(CancellationToken cancellationToken)
    {
        const string sql = """
IF OBJECT_ID(N'[dbo].[ErpConnections]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ErpConnections](
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [WorkspaceUserId] UNIQUEIDENTIFIER NOT NULL,
        [SystemKey] NVARCHAR(80) NOT NULL,
        [ApiKey] NVARCHAR(400) NULL,
        [ApiSecret] NVARCHAR(400) NULL,
        [CompanyCode] NVARCHAR(120) NULL,
        [DisplayName] NVARCHAR(180) NULL,
        [UpdatedAtUtc] DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_ErpConnections_WorkspaceUserId_SystemKey'
      AND object_id = OBJECT_ID(N'[dbo].[ErpConnections]')
)
BEGIN
    CREATE UNIQUE INDEX [IX_ErpConnections_WorkspaceUserId_SystemKey]
    ON [dbo].[ErpConnections]([WorkspaceUserId], [SystemKey]);
END;

IF OBJECT_ID(N'[dbo].[ErpTransferLogs]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ErpTransferLogs](
        [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        [WorkspaceUserId] UNIQUEIDENTIFIER NOT NULL,
        [SystemKey] NVARCHAR(80) NOT NULL,
        [OperationType] NVARCHAR(80) NOT NULL,
        [ReferenceNumber] NVARCHAR(120) NULL,
        [Success] BIT NOT NULL,
        [Message] NVARCHAR(800) NOT NULL,
        [CreatedAtUtc] DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_ErpTransferLogs_WorkspaceUserId_CreatedAtUtc'
      AND object_id = OBJECT_ID(N'[dbo].[ErpTransferLogs]')
)
BEGIN
    CREATE INDEX [IX_ErpTransferLogs_WorkspaceUserId_CreatedAtUtc]
    ON [dbo].[ErpTransferLogs]([WorkspaceUserId], [CreatedAtUtc]);
END;

IF OBJECT_ID(N'[dbo].[SeoDrafts]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SeoDrafts](
        [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        [WorkspaceUserId] UNIQUEIDENTIFIER NOT NULL,
        [TargetMarketplace] NVARCHAR(60) NOT NULL,
        [SourceLabel] NVARCHAR(80) NOT NULL,
        [SourceMarketplace] NVARCHAR(60) NULL,
        [SourceProductId] NVARCHAR(200) NOT NULL,
        [SourceVariantId] NVARCHAR(200) NULL,
        [GeneratedTitle] NVARCHAR(400) NOT NULL,
        [GeneratedDescription] NVARCHAR(MAX) NOT NULL,
        [SeoScore] INT NOT NULL,
        [Status] NVARCHAR(40) NOT NULL,
        [IssuesJson] NVARCHAR(MAX) NOT NULL,
        [CreatedAtUtc] DATETIME2 NOT NULL,
        [UpdatedAtUtc] DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_SeoDrafts_WorkspaceUserId_TargetMarketplace_UpdatedAtUtc'
      AND object_id = OBJECT_ID(N'[dbo].[SeoDrafts]')
)
BEGIN
    CREATE INDEX [IX_SeoDrafts_WorkspaceUserId_TargetMarketplace_UpdatedAtUtc]
    ON [dbo].[SeoDrafts]([WorkspaceUserId], [TargetMarketplace], [UpdatedAtUtc]);
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_SeoDrafts_WorkspaceUserId_SourceLabel_SourceMarketplace_TargetMarketplace'
      AND object_id = OBJECT_ID(N'[dbo].[SeoDrafts]')
)
BEGIN
    CREATE INDEX [IX_SeoDrafts_WorkspaceUserId_SourceLabel_SourceMarketplace_TargetMarketplace]
    ON [dbo].[SeoDrafts]([WorkspaceUserId], [SourceLabel], [SourceMarketplace], [TargetMarketplace]);
END;

IF OBJECT_ID(N'[dbo].[SeoRankObservations]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SeoRankObservations](
        [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        [WorkspaceUserId] UNIQUEIDENTIFIER NOT NULL,
        [Marketplace] NVARCHAR(60) NOT NULL,
        [Keyword] NVARCHAR(300) NOT NULL,
        [SourceProductId] NVARCHAR(200) NULL,
        [SourceVariantId] NVARCHAR(200) NULL,
        [ObservedRank] INT NOT NULL,
        [Impressions] INT NOT NULL,
        [Clicks] INT NOT NULL,
        [Orders] INT NOT NULL,
        [Revenue] DECIMAL(18,2) NOT NULL,
        [AdSpend] DECIMAL(18,2) NOT NULL,
        [ObservedAtUtc] DATETIME2 NOT NULL,
        [Note] NVARCHAR(600) NULL
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_SeoRankObservations_WorkspaceUserId_Marketplace_ObservedAtUtc'
      AND object_id = OBJECT_ID(N'[dbo].[SeoRankObservations]')
)
BEGIN
    CREATE INDEX [IX_SeoRankObservations_WorkspaceUserId_Marketplace_ObservedAtUtc]
    ON [dbo].[SeoRankObservations]([WorkspaceUserId], [Marketplace], [ObservedAtUtc]);
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_SeoRankObservations_WorkspaceUserId_Keyword_ObservedAtUtc'
      AND object_id = OBJECT_ID(N'[dbo].[SeoRankObservations]')
)
BEGIN
    CREATE INDEX [IX_SeoRankObservations_WorkspaceUserId_Keyword_ObservedAtUtc]
    ON [dbo].[SeoRankObservations]([WorkspaceUserId], [Keyword], [ObservedAtUtc]);
END;

IF OBJECT_ID(N'[dbo].[SeoTransferTasks]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SeoTransferTasks](
        [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        [WorkspaceUserId] UNIQUEIDENTIFIER NOT NULL,
        [TargetMarketplace] NVARCHAR(60) NOT NULL,
        [SourceLabel] NVARCHAR(80) NOT NULL,
        [SourceMarketplace] NVARCHAR(60) NULL,
        [SourceProductId] NVARCHAR(200) NOT NULL,
        [SourceVariantId] NVARCHAR(200) NULL,
        [Title] NVARCHAR(400) NOT NULL,
        [Description] NVARCHAR(MAX) NOT NULL,
        [SeoScore] INT NOT NULL,
        [DecisionStatus] NVARCHAR(30) NOT NULL,
        [DecisionReason] NVARCHAR(500) NOT NULL,
        [CreatedAtUtc] DATETIME2 NOT NULL,
        [UpdatedAtUtc] DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_SeoTransferTasks_WorkspaceUserId_TargetMarketplace_DecisionStatus'
      AND object_id = OBJECT_ID(N'[dbo].[SeoTransferTasks]')
)
BEGIN
    CREATE INDEX [IX_SeoTransferTasks_WorkspaceUserId_TargetMarketplace_DecisionStatus]
    ON [dbo].[SeoTransferTasks]([WorkspaceUserId], [TargetMarketplace], [DecisionStatus]);
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_SeoTransferTasks_WorkspaceUserId_UpdatedAtUtc'
      AND object_id = OBJECT_ID(N'[dbo].[SeoTransferTasks]')
)
BEGIN
    CREATE INDEX [IX_SeoTransferTasks_WorkspaceUserId_UpdatedAtUtc]
    ON [dbo].[SeoTransferTasks]([WorkspaceUserId], [UpdatedAtUtc]);
END;
""";

        await _dbContext.Database.ExecuteSqlRawAsync(sql, cancellationToken);
    }
}
