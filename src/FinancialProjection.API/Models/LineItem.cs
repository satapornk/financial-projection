namespace FinancialProjection.API.Models;

public class LineItem
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Tab { get; set; } = string.Empty;       // Income | Expenses | Assets | Debts
    public string? SubCategory { get; set; }              // Fixed | Variable | Investment | Saving | null
    public int? FinancialSubCategoryId { get; set; }
    public int? LineItemTemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsDefault { get; set; }
    public DateTime CreatedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public FinancialSubCategory? FinancialSubCategory { get; set; }
    public LineItemTemplate? LineItemTemplate { get; set; }
    public ICollection<MonthlyEntry> MonthlyEntries { get; set; } = [];
}
