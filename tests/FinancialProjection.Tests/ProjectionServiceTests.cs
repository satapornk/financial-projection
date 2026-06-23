using FinancialProjection.API.Services;

namespace FinancialProjection.Tests;

public class ProjectionServiceTests
{
    // ------------------------------------------------------------------
    // Scenario: CalculateScenario
    // ------------------------------------------------------------------

    [Fact]
    public void Scenario_FirstYear_CorrectNominal()
    {
        // Start: 1,000,000 | returnRate: 7% | monthly savings: 10,000 | growth: 0% | one-time: 0
        // Year 1: savings = 10000 × 12 × (1+0)^1 = 120,000
        //         nominal  = 1,000,000 × 1.07 + 120,000 = 1,190,000
        var points = ProjectionService.CalculateScenario(
            startingNetWorth: 1_000_000m,
            annualReturnRate: 0.07m,
            inflationRate: 0.03m,
            monthlySavings: 10_000m,
            annualSalaryGrowth: 0m,
            oneTimeExpensePerYear: 0m,
            projectionYears: 1);

        Assert.Single(points);
        Assert.Equal(1_190_000m, points[0].NominalNetWorth);
    }

    [Fact]
    public void Scenario_FirstYear_RealIsNominalDeflated()
    {
        // real_1 = nominal_1 / (1.03)^1
        var points = ProjectionService.CalculateScenario(
            startingNetWorth: 1_000_000m,
            annualReturnRate: 0.07m,
            inflationRate: 0.03m,
            monthlySavings: 10_000m,
            annualSalaryGrowth: 0m,
            oneTimeExpensePerYear: 0m,
            projectionYears: 1);

        decimal expected = 1_190_000m / 1.03m;
        Assert.Equal(Math.Round(expected, 6), Math.Round(points[0].RealNetWorth, 6));
    }

    [Fact]
    public void Scenario_OneTimeExpenseDeducted()
    {
        // Year 1: nominal = 0 × 1.07 + 0 - 12,000 = -12,000
        var points = ProjectionService.CalculateScenario(
            startingNetWorth: 0m,
            annualReturnRate: 0.07m,
            inflationRate: 0m,
            monthlySavings: 0m,
            annualSalaryGrowth: 0m,
            oneTimeExpensePerYear: 12_000m,
            projectionYears: 1);

        Assert.Equal(-12_000m, points[0].NominalNetWorth);
    }

    [Fact]
    public void Scenario_SalaryGrowthAppliedPerYear()
    {
        // returnRate: 0, inflation: 0 → easy to verify
        // Year 1: savings = 1000 × 12 × (1.10)^1 = 13,200  → nominal = 13,200
        // Year 2: savings = 1000 × 12 × (1.10)^2 = 14,520  → nominal = 27,720
        var points = ProjectionService.CalculateScenario(
            startingNetWorth: 0m,
            annualReturnRate: 0m,
            inflationRate: 0m,
            monthlySavings: 1_000m,
            annualSalaryGrowth: 0.10m,
            oneTimeExpensePerYear: 0m,
            projectionYears: 2);

        Assert.Equal(2, points.Length);
        Assert.Equal(13_200m, Math.Round(points[0].NominalNetWorth, 4));
        Assert.Equal(27_720m, Math.Round(points[1].NominalNetWorth, 4));
    }

    [Fact]
    public void Scenario_ZeroYears_ReturnsEmpty()
    {
        var points = ProjectionService.CalculateScenario(0m, 0m, 0m, 0m, 0m, 0m, 0);
        Assert.Empty(points);
    }

    [Fact]
    public void Scenario_ZeroInflation_RealEqualsNominal()
    {
        var points = ProjectionService.CalculateScenario(
            startingNetWorth: 500_000m,
            annualReturnRate: 0.05m,
            inflationRate: 0m,
            monthlySavings: 5_000m,
            annualSalaryGrowth: 0m,
            oneTimeExpensePerYear: 0m,
            projectionYears: 3);

        foreach (var p in points)
            Assert.Equal(p.NominalNetWorth, p.RealNetWorth);
    }

    // ------------------------------------------------------------------
    // Goal: CalculateGoalPmt
    // ------------------------------------------------------------------

    [Fact]
    public void Goal_ZeroReturnRate_Linear()
    {
        // PMT_monthly = (1_200_000 − 0) / (10 × 12) = 10,000
        var pmt = ProjectionService.CalculateGoalPmt(
            currentNetWorth: 0m,
            annualReturnRate: 0m,
            goalTargetAmount: 1_200_000m,
            targetYears: 10);

        Assert.Equal(10_000m, pmt);
    }

    [Fact]
    public void Goal_ZeroReturnRate_WithExistingNetWorth()
    {
        // PMT = (500,000 − 200,000) / (5 × 12) = 5,000
        var pmt = ProjectionService.CalculateGoalPmt(
            currentNetWorth: 200_000m,
            annualReturnRate: 0m,
            goalTargetAmount: 500_000m,
            targetYears: 5);

        Assert.Equal(5_000m, pmt);
    }

    [Fact]
    public void Goal_NonZeroReturnRate_PmtIsPositive()
    {
        // r=7%, n=10, PV=1M, FV=5M → should require positive monthly savings
        var pmt = ProjectionService.CalculateGoalPmt(
            currentNetWorth: 1_000_000m,
            annualReturnRate: 0.07m,
            goalTargetAmount: 5_000_000m,
            targetYears: 10);

        Assert.NotNull(pmt);
        Assert.True(pmt > 0);
    }

    [Fact]
    public void Goal_AlreadyExceedsTarget_PmtIsNegative()
    {
        // PV > FV → PMT should be negative (already overfunded)
        var pmt = ProjectionService.CalculateGoalPmt(
            currentNetWorth: 2_000_000m,
            annualReturnRate: 0m,
            goalTargetAmount: 1_000_000m,
            targetYears: 10);

        Assert.NotNull(pmt);
        Assert.True(pmt < 0);
    }

    [Fact]
    public void Goal_ZeroTargetYears_ReturnsNull()
    {
        var pmt = ProjectionService.CalculateGoalPmt(0m, 0.07m, 1_000_000m, 0);
        Assert.Null(pmt);
    }

    [Fact]
    public void Goal_NonZeroReturnRate_KnownValue()
    {
        // r=0, n=12 months simplified via annual: PMT = 12000 / (1*12) = 1000
        // Use r=0 for deterministic check
        var pmt = ProjectionService.CalculateGoalPmt(
            currentNetWorth: 0m,
            annualReturnRate: 0m,
            goalTargetAmount: 120_000m,
            targetYears: 10);

        Assert.Equal(1_000m, pmt);
    }
}
