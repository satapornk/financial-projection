namespace FinancialProjection.API.Models;

public class ApplicationUser
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Email { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? GoogleId { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<LineItem> LineItems { get; set; } = [];
    public ProjectionSettings? ProjectionSettings { get; set; }
}
