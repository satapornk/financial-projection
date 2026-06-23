namespace FinancialProjection.API.Models;

public class FinancialSubCategory
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string? UserId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsSystem { get; set; }
    public DateTime CreatedAt { get; set; }

    public FinancialCategory Category { get; set; } = null!;
    public ApplicationUser? User { get; set; }
    public ICollection<LineItem> LineItems { get; set; } = [];
    public ICollection<LineItemTemplate> LineItemTemplates { get; set; } = [];
}
