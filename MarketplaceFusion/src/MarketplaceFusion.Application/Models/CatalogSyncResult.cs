namespace MarketplaceFusion.Application.Models;

public sealed class CatalogSyncResult
{
    public int Created { get; set; }
    public int Merged { get; set; }
    public int ManualReviewRequired { get; set; }
}
