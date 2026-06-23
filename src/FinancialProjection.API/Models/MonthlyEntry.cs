namespace FinancialProjection.API.Models;

public class MonthlyEntry
{
    public int Id { get; set; }
    public int LineItemId { get; set; }
    public byte Month { get; set; }   // 1–12
    public decimal Amount { get; set; }
    public string? Note { get; set; }
    public DateTime UpdatedAt { get; set; }

    public LineItem LineItem { get; set; } = null!;
}
