namespace FinancialProjection.API.Models;

public class FinancialCategory
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsSystem { get; set; } = true;

    public ICollection<FinancialSubCategory> SubCategories { get; set; } = [];
    public ICollection<LineItemTemplate> LineItemTemplates { get; set; } = [];
}
