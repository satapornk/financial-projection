using Microsoft.EntityFrameworkCore;
using FinancialProjection.API.Data;
using FinancialProjection.API.DTOs;

namespace FinancialProjection.API.Services;

public class FinancialRatioService(AppDbContext db)
{
    /// <summary>Raw financial totals needed to compute the 7 ratios.</summary>
    public record FinancialTotals(
        decimal TotalIncome,
        decimal FixedExpenses,
        decimal VariableExpenses,
        decimal Investment,
        decimal Savings,
        decimal TotalAssets,
        decimal TotalDebts,
        decimal OtherExpenses = 0
    );

    /// <summary>
    /// Pure calculation — no DB access. Safe to call from unit tests.
    /// </summary>
    public static RatiosDto Calculate(FinancialTotals t, int year, int? month)
    {
        var totalExpenses = t.FixedExpenses + t.VariableExpenses + t.Investment + t.Savings + t.OtherExpenses;
        var availableCash = t.TotalIncome - totalExpenses;

        return new RatiosDto(
            NetWorth:             t.TotalAssets - t.TotalDebts,
            SurvivalRatio:        availableCash != 0 ? t.FixedExpenses / availableCash : null,
            DebtToAsset:          t.TotalAssets != 0 ? t.TotalDebts    / t.TotalAssets : null,
            FixedExpenseRatio:    t.TotalAssets != 0 ? t.FixedExpenses    / t.TotalAssets : null,
            VariableExpenseRatio: t.TotalAssets != 0 ? t.VariableExpenses / t.TotalAssets : null,
            InvestmentRatio:      t.TotalAssets != 0 ? t.Investment        / t.TotalAssets : null,
            SavingsRatio:         t.TotalAssets != 0 ? t.Savings           / t.TotalAssets : null,
            Year:  year,
            Month: month,
            ExtraExpenseRatios: []
        );
    }

    /// <summary>
    /// Queries the DB for the given user/year/month and returns computed ratios.
    /// If <paramref name="month"/> is null, uses the latest month that has any entry &gt; 0.
    /// </summary>
    public async Task<RatiosDto> GetRatiosAsync(string userId, int year, int? month)
    {
        // Resolve latest month when not specified
        if (month is null)
        {
            month = await db.MonthlyEntries
                .Where(e => e.LineItem.UserId == userId && e.LineItem.Year == year && e.Amount > 0)
                .Select(e => (int?)e.Month)
                .MaxAsync();
        }

        if (month is null)
            return Calculate(new FinancialTotals(0, 0, 0, 0, 0, 0, 0), year, null);

        // Sum amounts grouped by tab + subCategory for the resolved month
        var groups = await db.MonthlyEntries
            .Where(e => e.LineItem.UserId == userId
                     && e.LineItem.Year   == year
                     && e.Month           == (byte)month)
            .GroupBy(e => new
            {
                e.LineItem.Tab,
                SubCat = e.LineItem.SubCategory,
                SubCategoryId = e.LineItem.FinancialSubCategoryId,
                SubCategoryName = e.LineItem.FinancialSubCategory == null ? null : e.LineItem.FinancialSubCategory.Name,
                SubCategoryIsSystem = e.LineItem.FinancialSubCategory != null && e.LineItem.FinancialSubCategory.IsSystem,
            })
            .Select(g => new
            {
                g.Key.Tab,
                g.Key.SubCat,
                g.Key.SubCategoryId,
                g.Key.SubCategoryName,
                g.Key.SubCategoryIsSystem,
                Total = g.Sum(e => e.Amount)
            })
            .ToListAsync();

        decimal SumTab(string tab) =>
            groups.Where(g => g.Tab == tab).Sum(g => g.Total);

        decimal SumTabSub(string tab, string sub) =>
            groups.Where(g => g.Tab == tab && g.SubCat == sub).Sum(g => g.Total);

        var extraExpenseGroups = groups
            .Where(g => g.Tab == "Expenses"
                     && g.SubCategoryId is not null
                     && !g.SubCategoryIsSystem)
            .ToList();

        var totals = new FinancialTotals(
            TotalIncome:      SumTab("Income"),
            FixedExpenses:    SumTabSub("Expenses", "Fixed"),
            VariableExpenses: SumTabSub("Expenses", "Variable"),
            Investment:       SumTabSub("Expenses", "Investment"),
            Savings:          SumTabSub("Expenses", "Saving"),
            TotalAssets:      SumTab("Assets"),
            TotalDebts:       SumTab("Debts"),
            OtherExpenses:    extraExpenseGroups.Sum(g => g.Total)
        );

        var ratios = Calculate(totals, year, month);
        var extraExpenseRatios = extraExpenseGroups
            .Select(g => new ExpenseSubCategoryRatioDto(
                g.SubCategoryId!.Value,
                g.SubCategoryName ?? g.SubCat ?? "Custom",
                g.Total,
                totals.TotalAssets != 0 ? g.Total / totals.TotalAssets : null))
            .ToList();

        return ratios with { ExtraExpenseRatios = extraExpenseRatios };
    }
}
