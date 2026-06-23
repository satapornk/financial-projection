namespace FinancialProjection.API.DTOs;

public record ExpenseSubCategoryRatioDto(
    int SubCategoryId,
    string Name,
    decimal Amount,
    decimal? Ratio
);

/// <summary>7 financial health ratios for a specific year/month snapshot.</summary>
public record RatiosDto(
    decimal  NetWorth,
    decimal? SurvivalRatio,
    decimal? DebtToAsset,
    decimal? FixedExpenseRatio,
    decimal? VariableExpenseRatio,
    decimal? InvestmentRatio,
    decimal? SavingsRatio,
    int      Year,
    int?     Month,          // null = no data found
    List<ExpenseSubCategoryRatioDto> ExtraExpenseRatios
);
