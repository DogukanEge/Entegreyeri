using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Infrastructure.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddMarketplaceFusionCore();

await using var provider = services.BuildServiceProvider();

var catalogSync = provider.GetRequiredService<CatalogBootstrapService>();
var orderSync = provider.GetRequiredService<OrderToErpSyncService>();
var dashboard = provider.GetRequiredService<DashboardService>();

var catalogResult = await catalogSync.SyncAsync();
var orderResult = await orderSync.SyncAsync();
var snapshot = await dashboard.GetSnapshotAsync();

Console.WriteLine("=== MarketplaceFusion Worker ===");
Console.WriteLine($"Catalog Sync -> Created: {catalogResult.Created}, Merged: {catalogResult.Merged}, Review: {catalogResult.ManualReviewRequired}");
Console.WriteLine($"Order Sync   -> ERP Orders: {orderResult.OrdersPushedToErp}, Resolved Lines: {orderResult.LinesResolved}, Queued: {orderResult.LinesQueuedForReview}");
Console.WriteLine($"Dashboard    -> Canonical: {snapshot.CanonicalProductCount}, Alias: {snapshot.AliasCount}, Unresolved: {snapshot.UnresolvedLineCount}, ERP Pushed: {snapshot.PushedErpOrderCount}");
