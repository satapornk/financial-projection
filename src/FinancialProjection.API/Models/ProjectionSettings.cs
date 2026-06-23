namespace FinancialProjection.API.Models;

public class ProjectionSettings
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public decimal? AnnualReturnRate { get; set; }        // e.g. 0.0700 = 7%
    public decimal? InflationRate { get; set; }           // e.g. 0.0300 = 3%
    public decimal? MonthlySavings { get; set; }
    public decimal? AnnualSalaryGrowth { get; set; }      // e.g. 0.0500 = 5%
    public decimal? OneTimeExpensePerYear { get; set; }
    public byte ProjectionYears { get; set; } = 10;
    public decimal? GoalTargetAmount { get; set; }
    public byte? GoalTargetYears { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;
}
