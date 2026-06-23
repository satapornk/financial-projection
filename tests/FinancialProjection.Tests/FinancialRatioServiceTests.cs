using FinancialProjection.API.Services;
using static FinancialProjection.API.Services.FinancialRatioService;

namespace FinancialProjection.Tests;

public class FinancialRatioServiceTests
{
    // ------------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------------

    private static FinancialTotals Make(
        decimal income = 0,
        decimal fixedExp = 0,
        decimal varExp = 0,
        decimal invest = 0,
        decimal savings = 0,
        decimal assets = 0,
        decimal debts = 0) =>
        new(income, fixedExp, varExp, invest, savings, assets, debts);

    // ------------------------------------------------------------------
    // Net Worth
    // ------------------------------------------------------------------

    [Fact]
    public void NetWorth_AssetsMinusDebts()
    {
        var t = Make(assets: 1_000_000, debts: 300_000);
        var r = FinancialRatioService.Calculate(t, 2025, 3);
        Assert.Equal(700_000m, r.NetWorth);
    }

    [Fact]
    public void NetWorth_IsZeroWhenBothZero()
    {
        var t = Make();
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Equal(0m, r.NetWorth);
    }

    [Fact]
    public void NetWorth_CanBeNegative()
    {
        var t = Make(assets: 100_000, debts: 200_000);
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Equal(-100_000m, r.NetWorth);
    }

    // ------------------------------------------------------------------
    // Survival Ratio = FixedExpenses / AvailableCash
    // AvailableCash = TotalIncome − TotalExpenses
    // ------------------------------------------------------------------

    [Fact]
    public void SurvivalRatio_CorrectFormula()
    {
        // Income=50000, FixedExp=20000, Total Exp=30000 → AvailableCash=20000
        // SurvivalRatio = 20000/20000 = 1
        var t = Make(income: 50_000, fixedExp: 20_000, varExp: 10_000);
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Equal(1m, r.SurvivalRatio);
    }

    [Fact]
    public void SurvivalRatio_NullWhenAvailableCashIsZero()
    {
        // Income == TotalExpenses → AvailableCash = 0
        var t = Make(income: 30_000, fixedExp: 30_000);
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Null(r.SurvivalRatio);
    }

    [Fact]
    public void SurvivalRatio_NullWhenNoData()
    {
        var r = FinancialRatioService.Calculate(Make(), 2025, null);
        Assert.Null(r.SurvivalRatio);
    }

    // ------------------------------------------------------------------
    // Debt-to-Asset = Debts / Assets
    // ------------------------------------------------------------------

    [Fact]
    public void DebtToAsset_CorrectFormula()
    {
        var t = Make(assets: 1_000_000, debts: 250_000);
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Equal(0.25m, r.DebtToAsset);
    }

    [Fact]
    public void DebtToAsset_NullWhenAssetsZero()
    {
        var t = Make(debts: 50_000);
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Null(r.DebtToAsset);
    }

    // ------------------------------------------------------------------
    // Expense Ratios (Fixed, Variable, Investment, Savings) / Assets
    // ------------------------------------------------------------------

    [Fact]
    public void FixedExpenseRatio_CorrectFormula()
    {
        var t = Make(assets: 500_000, fixedExp: 50_000);
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Equal(0.1m, r.FixedExpenseRatio);
    }

    [Fact]
    public void VariableExpenseRatio_NullWhenAssetsZero()
    {
        var t = Make(varExp: 10_000);
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Null(r.VariableExpenseRatio);
    }

    [Fact]
    public void InvestmentRatio_CorrectFormula()
    {
        var t = Make(assets: 1_000_000, invest: 100_000);
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Equal(0.1m, r.InvestmentRatio);
    }

    [Fact]
    public void SavingsRatio_CorrectFormula()
    {
        var t = Make(assets: 1_000_000, savings: 200_000);
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Equal(0.2m, r.SavingsRatio);
    }

    [Fact]
    public void SavingsRatio_NullWhenAssetsZero()
    {
        var t = Make(savings: 5_000);
        var r = FinancialRatioService.Calculate(t, 2025, 1);
        Assert.Null(r.SavingsRatio);
    }

    // ------------------------------------------------------------------
    // All zeros → no exceptions, predictable nulls
    // ------------------------------------------------------------------

    [Fact]
    public void AllZeros_NoExceptions_AllNullExceptNetWorth()
    {
        var r = FinancialRatioService.Calculate(Make(), 2025, 1);

        Assert.Equal(0m, r.NetWorth);
        Assert.Null(r.SurvivalRatio);
        Assert.Null(r.DebtToAsset);
        Assert.Null(r.FixedExpenseRatio);
        Assert.Null(r.VariableExpenseRatio);
        Assert.Null(r.InvestmentRatio);
        Assert.Null(r.SavingsRatio);
    }

    // ------------------------------------------------------------------
    // Metadata echoed back
    // ------------------------------------------------------------------

    [Fact]
    public void Metadata_YearAndMonthPassedThrough()
    {
        var r = FinancialRatioService.Calculate(Make(), 2025, 6);
        Assert.Equal(2025, r.Year);
        Assert.Equal(6, r.Month);
    }

    [Fact]
    public void Metadata_NullMonthPassedThrough()
    {
        var r = FinancialRatioService.Calculate(Make(), 2025, null);
        Assert.Null(r.Month);
    }
}
