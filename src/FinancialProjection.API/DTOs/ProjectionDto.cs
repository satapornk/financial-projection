namespace FinancialProjection.API.DTOs;

public record ProjectionSettingsDto(
    decimal? AnnualReturnRate,
    decimal? InflationRate,
    decimal? MonthlySavings,
    decimal? AnnualSalaryGrowth,
    decimal? OneTimeExpensePerYear,
    int ProjectionYears,
    decimal? GoalTargetAmount,
    int? GoalTargetYears
);

public record UpdateProjectionSettingsRequest(
    decimal? AnnualReturnRate,
    decimal? InflationRate,
    decimal? MonthlySavings,
    decimal? AnnualSalaryGrowth,
    decimal? OneTimeExpensePerYear,
    int ProjectionYears,
    decimal? GoalTargetAmount,
    int? GoalTargetYears
);

public record ScenarioDto(
    string[] Labels,
    decimal[] Nominal,
    decimal[] Real,
    decimal StartingNetWorth
);

public record GoalDto(
    decimal? RequiredMonthlySavings,
    decimal StartingNetWorth
);
