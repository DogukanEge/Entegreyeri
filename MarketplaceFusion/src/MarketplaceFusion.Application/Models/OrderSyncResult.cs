namespace MarketplaceFusion.Application.Models;

public sealed class OrderSyncResult
{
    public int OrdersPushedToErp { get; set; }
    public int LinesResolved { get; set; }
    public int LinesQueuedForReview { get; set; }
}
