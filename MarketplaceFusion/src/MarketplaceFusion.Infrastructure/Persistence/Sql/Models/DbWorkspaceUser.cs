namespace MarketplaceFusion.Infrastructure.Persistence.Sql.Models;

public sealed class DbWorkspaceUser
{
    public Guid Id { get; set; }
    public required string DisplayName { get; set; }
    public string? CompanyName { get; set; }
    public string? ContactEmail { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public bool IsActive { get; set; }
}
