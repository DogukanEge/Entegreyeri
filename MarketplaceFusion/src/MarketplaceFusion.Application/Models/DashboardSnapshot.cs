using MarketplaceFusion.Domain.Entities;

namespace MarketplaceFusion.Application.Models;

public sealed class DashboardSnapshot
{
    public string ActiveWorkspaceName { get; init; } = "Default Workspace";
    public bool TrendyolConnected { get; init; }
    public bool HepsiburadaConnected { get; init; }
    public int TrendyolApiProductCount { get; init; }
    public int HepsiburadaApiProductCount { get; init; }
    public int CanonicalProductCount { get; init; }
    public int AliasCount { get; init; }
    public int UnresolvedLineCount { get; init; }
    public int PushedErpOrderCount { get; init; }
    public required List<CanonicalProduct> LatestPool { get; init; }
}
