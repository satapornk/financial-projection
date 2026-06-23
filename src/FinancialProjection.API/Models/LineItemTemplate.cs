namespace FinancialProjection.API.Models;

public class LineItemTemplate
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public int? SubCategoryId { get; set; }
    public string? UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsSystem { get; set; }
    public DateTime CreatedAt { get; set; }

    public FinancialCategory Category { get; set; } = null!;
    public FinancialSubCategory? SubCategory { get; set; }
    public ApplicationUser? User { get; set; }
    public ICollection<LineItem> LineItems { get; set; } = [];
    public ICollection<DisabledSystemLineItemTemplate> DisabledForUsers { get; set; } = [];
}
