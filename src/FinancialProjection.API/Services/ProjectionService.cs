using Microsoft.EntityFrameworkCore;
using FinancialProjection.API.Data;
using FinancialProjection.API.DTOs;

namespace FinancialProjection.API.Services;

public class ProjectionService(AppDbContext db)
{
    public record ScenarioPoint(int YearOffset, decimal NominalNetWorth, decimal RealNetWorth);

    /// <summary>
    /// Pure scenario calculation — no DB access. Safe to call from unit tests.
    /// Formula (per year t, 1-indexed):
    ///   savings_t  = monthlySavings × 12 × (1 + salaryGrowth)^t
    ///   nominal_t  = nominal_{t-1} × (1 + returnRate) + savings_t − oneTimeExpense
    ///   real_t     = nominal_t / (1 + inflationRate)^t
    /// </summary>
    public static ScenarioPoint[] CalculateScenario(
        decimal startingNetWorth,
        decimal annualReturnRate,
        decimal inflationRate,
        decimal monthlySavings,
        decimal annualSalaryGrowth,
        decimal oneTimeExpensePerYear,
        int projectionYears)
    {
        if (projectionYears <= 0) return [];

        var result = new ScenarioPoint[projectionYears];
        decimal nominal = startingNetWorth;

        for (int t = 1; t <= projectionYears; t++)
        {
            decimal savings = monthlySavings * 12m * (decimal)Math.Pow((double)(1m + annualSalaryGrowth), t);
            nominal = nominal * (1m + annualReturnRate) + savings - oneTimeExpensePerYear;

            decimal inflationFactor = (decimal)Math.Pow((double)(1m + inflationRate), t);
            decimal real = inflationFactor == 0m ? nominal : nominal / inflationFactor;

            result[t - 1] = new ScenarioPoint(t, nominal, real);
        }

        return result;
    }

    /// <summary>
    /// Pure goal PMT calculation — no DB access.
    /// PMT (annual) = (FV − PV × (1+r)^n) × r / ((1+r)^n − 1)
    /// Monthly = annual PMT / 12
    /// If r = 0: monthly = (FV − PV) / (n × 12)  [linear]
    /// Returns null if the calculation is not possible (e.g. goal already met).
    /// </summary>
    public static decimal? CalculateGoalPmt(
        decimal currentNetWorth,
        decimal annualReturnRate,
        decimal goalTargetAmount,
        int targetYears)
    {
        if (targetYears <= 0) return null;

        decimal r = annualReturnRate;
        decimal pv = currentNetWorth;
        decimal fv = goalTargetAmount;
        int n = targetYears;

        if (r == 0m)
        {
            // Linear interpolation
            decimal total = fv - pv;
            return total / (n * 12m);
        }

        double rn = Math.Pow((double)(1m + r), n);
        decimal rnDecimal = (decimal)rn;
        decimal denominator = rnDecimal - 1m;

        if (denominator == 0m) return null;

        // Annual PMT
        decimal annualPmt = (fv - pv * rnDecimal) * r / denominator;

        // Monthly PMT
        return annualPmt / 12m;
    }

    /// <summary>
    /// Queries the DB for the latest net worth (Assets − Debts) for the given user.
    /// Uses the latest month that has any entry &gt; 0 across all years.
    /// </summary>
    public async Task<decimal> GetCurrentNetWorthAsync(string userId)
    {
        // Find latest year + month with data
        var latestEntry = await db.MonthlyEntries
            .Where(e => e.LineItem.UserId == userId && e.Amount > 0)
            .OrderByDescending(e => e.LineItem.Year)
            .ThenByDescending(e => e.Month)
            .FirstOrDefaultAsync();

        if (latestEntry is null) return 0m;

        int year = latestEntry.LineItem.Year;
        int month = latestEntry.Month;

        var groups = await db.MonthlyEntries
            .Where(e => e.LineItem.UserId == userId
                     && e.LineItem.Year   == year
                     && e.Month           == (byte)month)
            .GroupBy(e => e.LineItem.Tab)
            .Select(g => new { Tab = g.Key, Total = g.Sum(e => e.Amount) })
            .ToListAsync();

        decimal assets = groups.Where(g => g.Tab == "Assets").Sum(g => g.Total);
        decimal debts  = groups.Where(g => g.Tab == "Debts").Sum(g => g.Total);

        return assets - debts;
    }

    /// <summary>Retrieves saved settings for the user, or null if none exist.</summary>
    public async Task<ProjectionSettingsDto?> GetSettingsAsync(string userId)
    {
        var s = await db.ProjectionSettings
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (s is null) return null;

        return new ProjectionSettingsDto(
            s.AnnualReturnRate,
            s.InflationRate,
            s.MonthlySavings,
            s.AnnualSalaryGrowth,
            s.OneTimeExpensePerYear,
            s.ProjectionYears,
            s.GoalTargetAmount,
            s.GoalTargetYears.HasValue ? (int?)s.GoalTargetYears.Value : null
        );
    }

    /// <summary>Upserts projection settings for the user.</summary>
    public async Task SaveSettingsAsync(string userId, UpdateProjectionSettingsRequest req)
    {
        var existing = await db.ProjectionSettings
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (existing is null)
        {
            existing = new Models.ProjectionSettings { UserId = userId };
            db.ProjectionSettings.Add(existing);
        }

        existing.AnnualReturnRate      = req.AnnualReturnRate;
        existing.InflationRate         = req.InflationRate;
        existing.MonthlySavings        = req.MonthlySavings;
        existing.AnnualSalaryGrowth    = req.AnnualSalaryGrowth;
        existing.OneTimeExpensePerYear = req.OneTimeExpensePerYear;
        existing.ProjectionYears       = (byte)Math.Clamp(req.ProjectionYears, 1, 10);
        existing.GoalTargetAmount      = req.GoalTargetAmount;
        existing.GoalTargetYears       = req.GoalTargetYears.HasValue ? (byte?)req.GoalTargetYears.Value : null;
        existing.UpdatedAt             = DateTime.UtcNow;

        await db.SaveChangesAsync();
    }
}
