namespace MarketplaceFusion.Application.Models;

public sealed class ErpAdapterCallResult
{
    public bool Success { get; init; }
    public required string Message { get; init; }

    public static ErpAdapterCallResult Ok(string message) => new()
    {
        Success = true,
        Message = message
    };

    public static ErpAdapterCallResult Fail(string message) => new()
    {
        Success = false,
        Message = message
    };
}
