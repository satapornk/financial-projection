namespace FinancialProjection.API.Models;

public class DisabledSystemLineItemTemplate
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int LineItemTemplateId { get; set; }
    public DateTime CreatedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public LineItemTemplate LineItemTemplate { get; set; } = null!;
}
