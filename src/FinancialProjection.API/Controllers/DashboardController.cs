using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancialProjection.API.Data;
using FinancialProjection.API.DTOs;
using FinancialProjection.API.Services;

namespace FinancialProjection.API.Controllers;

[ApiController]
[Route("api/v1/dashboard")]
[Authorize]
public class DashboardController(FinancialRatioService ratioService, AppDbContext db) : ControllerBase
{
    private static readonly string[] MonthLabels =
        ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

    private static readonly string[] SeriesNames =
        ["Income", "Total Expense", "Assets", "Debts"];

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException();

    /// <summary>
    /// GET /api/v1/dashboard/ratios?year={year}&amp;month={month}
    /// Returns 7 financial ratios. If month is omitted, uses the latest month with data.
    /// </summary>
    [HttpGet("ratios")]
    public async Task<IActionResult> GetRatios(
        [FromQuery] int year,
        [FromQuery] int? month = null)
    {
        if (year < 1900 || year > 2100)
            return BadRequest(new { error = "Invalid year." });

        if (month.HasValue && (month < 1 || month > 12))
            return BadRequest(new { error = "Month must be between 1 and 12." });

        var userId = GetUserId();
        var ratios = await ratioService.GetRatiosAsync(userId, year, month);
        return Ok(ratios);
    }

    /// <summary>
    /// GET /api/v1/dashboard/trend?year={year}
    /// Returns monthly totals (Jan–Dec) for 4 series: Income, Total Expense, Assets, Debts.
    /// Months with no data return 0.
    /// </summary>
    [HttpGet("trend")]
    public async Task<IActionResult> GetYearTrend([FromQuery] int year)
    {
        if (year < 1900 || year > 2100)
            return BadRequest(new { error = "Invalid year." });

        var userId = GetUserId();

        var entries = await db.MonthlyEntries
            .Where(e => e.LineItem.UserId == userId && e.LineItem.Year == year)
            .Select(e => new
            {
                e.Month,
                e.Amount,
                e.LineItem.Tab,
                SubCategory = e.LineItem.SubCategory,
            })
            .ToListAsync();

        var income       = new decimal[12];
        var totalExpense = new decimal[12];
        var assets       = new decimal[12];
        var debts        = new decimal[12];

        foreach (var e in entries)
        {
            int idx = e.Month - 1;
            switch (e.Tab)
            {
                case "Income":   income[idx]       += e.Amount; break;
                case "Expenses": totalExpense[idx] += e.Amount; break;
                case "Assets":   assets[idx]       += e.Amount; break;
                case "Debts":    debts[idx]         += e.Amount; break;
            }
        }

        var result = new TrendDto(
            Labels: MonthLabels,
            Series:
            [
                new TrendSeriesDto("Income",        income),
                new TrendSeriesDto("Total Expense", totalExpense),
                new TrendSeriesDto("Assets",        assets),
                new TrendSeriesDto("Debts",         debts),
            ]
        );

        return Ok(result);
    }

    /// <summary>
    /// GET /api/v1/dashboard/trend/all
    /// Returns yearly totals for all years that have at least one entry &gt; 0.
    /// </summary>
    [HttpGet("trend/all")]
    public async Task<IActionResult> GetAllTimeTrend()
    {
        var userId = GetUserId();

        // Years that have at least one entry > 0
        var activeYears = await db.MonthlyEntries
            .Where(e => e.LineItem.UserId == userId && e.Amount > 0)
            .Select(e => e.LineItem.Year)
            .Distinct()
            .OrderBy(y => y)
            .ToListAsync();

        if (activeYears.Count == 0)
        {
            return Ok(new TrendDto(Labels: [], Series:
            [
                new TrendSeriesDto("Income",        []),
                new TrendSeriesDto("Total Expense", []),
                new TrendSeriesDto("Assets",        []),
                new TrendSeriesDto("Debts",         []),
            ]));
        }

        var entries = await db.MonthlyEntries
            .Where(e => e.LineItem.UserId == userId && activeYears.Contains(e.LineItem.Year))
            .Select(e => new
            {
                Year   = e.LineItem.Year,
                e.Amount,
                e.LineItem.Tab,
            })
            .ToListAsync();

        int n = activeYears.Count;
        var income       = new decimal[n];
        var totalExpense = new decimal[n];
        var assets       = new decimal[n];
        var debts        = new decimal[n];

        foreach (var e in entries)
        {
            int idx = activeYears.IndexOf(e.Year);
            switch (e.Tab)
            {
                case "Income":   income[idx]       += e.Amount; break;
                case "Expenses": totalExpense[idx] += e.Amount; break;
                case "Assets":   assets[idx]       += e.Amount; break;
                case "Debts":    debts[idx]         += e.Amount; break;
            }
        }

        var labels = activeYears.Select(y => y.ToString()).ToArray();

        var result = new TrendDto(
            Labels: labels,
            Series:
            [
                new TrendSeriesDto("Income",        income),
                new TrendSeriesDto("Total Expense", totalExpense),
                new TrendSeriesDto("Assets",        assets),
                new TrendSeriesDto("Debts",         debts),
            ]
        );

        return Ok(result);
    }
}
