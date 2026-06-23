using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinancialProjection.API.DTOs;
using FinancialProjection.API.Services;

namespace FinancialProjection.API.Controllers;

[ApiController]
[Route("api/v1/projection")]
[Authorize]
public class ProjectionController(ProjectionService projectionService) : ControllerBase
{
    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException();

    /// <summary>
    /// GET /api/v1/projection/settings
    /// Returns saved projection settings for the current user, or null if none saved.
    /// </summary>
    [HttpGet("settings")]
    public async Task<IActionResult> GetSettings()
    {
        var userId = GetUserId();
        var settings = await projectionService.GetSettingsAsync(userId);
        return Ok(settings);
    }

    /// <summary>
    /// PUT /api/v1/projection/settings
    /// Upserts projection settings for the current user.
    /// </summary>
    [HttpPut("settings")]
    public async Task<IActionResult> UpdateSettings([FromBody] UpdateProjectionSettingsRequest req)
    {
        if (req.ProjectionYears < 1 || req.ProjectionYears > 10)
            return BadRequest(new { error = "ProjectionYears must be between 1 and 10." });

        var userId = GetUserId();
        await projectionService.SaveSettingsAsync(userId, req);
        return NoContent();
    }

    /// <summary>
    /// GET /api/v1/projection/scenario
    /// Loads saved settings + current net worth from DB, runs scenario, returns chart data.
    /// </summary>
    [HttpGet("scenario")]
    public async Task<IActionResult> GetScenario()
    {
        var userId = GetUserId();
        var settings = await projectionService.GetSettingsAsync(userId);

        if (settings is null)
            return Ok(new ScenarioDto([], [], [], 0m));

        var netWorth = await projectionService.GetCurrentNetWorthAsync(userId);

        var points = ProjectionService.CalculateScenario(
            startingNetWorth:      netWorth,
            annualReturnRate:      settings.AnnualReturnRate      ?? 0m,
            inflationRate:         settings.InflationRate          ?? 0m,
            monthlySavings:        settings.MonthlySavings         ?? 0m,
            annualSalaryGrowth:    settings.AnnualSalaryGrowth     ?? 0m,
            oneTimeExpensePerYear: settings.OneTimeExpensePerYear  ?? 0m,
            projectionYears:       settings.ProjectionYears);

        var labels  = points.Select(p => $"ปี {p.YearOffset}").ToArray();
        var nominal = points.Select(p => p.NominalNetWorth).ToArray();
        var real    = points.Select(p => p.RealNetWorth).ToArray();

        return Ok(new ScenarioDto(labels, nominal, real, netWorth));
    }

    /// <summary>
    /// GET /api/v1/projection/goal
    /// Calculates required monthly savings to reach the goal target.
    /// </summary>
    [HttpGet("goal")]
    public async Task<IActionResult> GetGoal()
    {
        var userId = GetUserId();
        var settings = await projectionService.GetSettingsAsync(userId);

        if (settings is null || settings.GoalTargetAmount is null || settings.GoalTargetYears is null)
            return Ok(new GoalDto(null, 0m));

        var netWorth = await projectionService.GetCurrentNetWorthAsync(userId);

        var pmt = ProjectionService.CalculateGoalPmt(
            currentNetWorth:  netWorth,
            annualReturnRate: settings.AnnualReturnRate ?? 0m,
            goalTargetAmount: settings.GoalTargetAmount.Value,
            targetYears:      settings.GoalTargetYears.Value);

        return Ok(new GoalDto(pmt, netWorth));
    }
}
