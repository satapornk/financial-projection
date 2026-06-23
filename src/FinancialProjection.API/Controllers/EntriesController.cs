using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancialProjection.API.Data;
using FinancialProjection.API.DTOs;
using FinancialProjection.API.Models;

namespace FinancialProjection.API.Controllers;

[ApiController]
[Route("api/v1/entries")]
[Authorize]
public class EntriesController(AppDbContext db) : ControllerBase
{
    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException();

    /// <summary>
    /// GET /api/v1/entries?year=2025&tab=Income
    /// Returns all line items with 12 monthly amounts (0 for months with no entry).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetEntries([FromQuery] int year, [FromQuery] string tab)
    {
        if (year < 1900 || year > 2100)
            return BadRequest(new { error = "Invalid year." });

        if (string.IsNullOrWhiteSpace(tab))
            return BadRequest(new { error = "Tab is required." });

        var userId = GetUserId();

        var lineItems = await db.LineItems
            .Where(l => l.UserId == userId && l.Year == year && l.Tab == tab)
            .OrderBy(l => l.SortOrder)
            .ThenBy(l => l.Id)
            .Include(l => l.FinancialSubCategory)
            .Include(l => l.MonthlyEntries)
            .ToListAsync();

        var result = lineItems.Select(l =>
        {
            var entryMap = l.MonthlyEntries.ToDictionary(e => e.Month, e => e);
            var entries = Enumerable.Range(1, 12)
                .Select(m =>
                {
                    var e = entryMap.GetValueOrDefault((byte)m);
                    return new MonthAmountDto((byte)m, e?.Amount ?? 0m, e?.Note);
                })
                .ToList();

            return new GridDataDto(
                l.Id,
                l.Name,
                l.SubCategory,
                l.FinancialSubCategoryId,
                l.FinancialSubCategory?.Name,
                l.LineItemTemplateId,
                l.IsDefault,
                entries);
        }).ToList();

        return Ok(result);
    }

    /// <summary>
    /// PUT /api/v1/entries/{lineItemId}/{month}
    /// Upserts a monthly amount for the given line item.
    /// </summary>
    [HttpPut("{lineItemId:int}/{month:int}")]
    public async Task<IActionResult> UpsertEntry(
        int lineItemId,
        int month,
        [FromBody] UpsertEntryRequest request)
    {
        if (month < 1 || month > 12)
            return BadRequest(new { error = "Month must be between 1 and 12." });

        var userId = GetUserId();

        var lineItem = await db.LineItems.FindAsync(lineItemId);
        if (lineItem is null) return NotFound();
        if (lineItem.UserId != userId) return Forbid();

        var entry = await db.MonthlyEntries
            .FirstOrDefaultAsync(e => e.LineItemId == lineItemId && e.Month == (byte)month);

        if (entry is null)
        {
            entry = new MonthlyEntry
            {
                LineItemId = lineItemId,
                Month      = (byte)month,
                Amount     = request.Amount,
                Note       = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
                UpdatedAt  = DateTime.UtcNow,
            };
            db.MonthlyEntries.Add(entry);
        }
        else
        {
            entry.Amount    = request.Amount;
            entry.Note      = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
            entry.UpdatedAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        return Ok(new MonthAmountDto((byte)month, entry.Amount, entry.Note));
    }
}
