using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancialProjection.API.Data;
using FinancialProjection.API.DTOs;
using FinancialProjection.API.Models;
using FinancialProjection.API.Services;

namespace FinancialProjection.API.Controllers;

[ApiController]
[Route("api/v1/lineitems")]
[Authorize]
public class LineItemsController(AppDbContext db, SeedDataService seedService) : ControllerBase
{
    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException();

    [HttpGet]
    public async Task<IActionResult> GetLineItems([FromQuery] int year, [FromQuery] string tab)
    {
        if (year < 1900 || year > 2100)
            return BadRequest(new { error = "Invalid year." });

        var userId = GetUserId();

        await seedService.SeedIfEmptyAsync(userId, year);

        var items = await db.LineItems
            .Include(l => l.FinancialSubCategory)
            .Where(l => l.UserId == userId && l.Year == year && l.Tab == tab)
            .OrderBy(l => l.SortOrder)
            .ThenBy(l => l.Id)
            .Select(l => new LineItemDto(
                l.Id,
                l.Tab,
                l.SubCategory,
                l.FinancialSubCategoryId,
                l.FinancialSubCategory == null ? null : l.FinancialSubCategory.Name,
                l.LineItemTemplateId,
                l.Name,
                l.SortOrder,
                l.IsDefault))
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> CreateLineItem([FromBody] CreateLineItemRequest request)
    {
        var userId = GetUserId();

        var subCategory = await ResolveSubCategoryAsync(userId, request.Tab, request.SubCategoryId, request.SubCategory);
        if (request.SubCategoryId is not null && subCategory is null)
            return BadRequest(new { error = "Invalid sub-category." });

        var item = new LineItem
        {
            UserId      = userId,
            Year        = request.Year,
            Tab         = request.Tab,
            SubCategory = subCategory?.Code ?? request.SubCategory,
            FinancialSubCategoryId = subCategory?.Id,
            Name        = request.Name,
            SortOrder   = await db.LineItems
                              .Where(l => l.UserId == userId && l.Year == request.Year && l.Tab == request.Tab)
                              .MaxAsync(l => (int?)l.SortOrder) + 1 ?? 1,
            IsDefault   = false,
            CreatedAt   = DateTime.UtcNow,
        };

        db.LineItems.Add(item);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetLineItems),
            new { year = item.Year, tab = item.Tab },
            new LineItemDto(
                item.Id,
                item.Tab,
                item.SubCategory,
                item.FinancialSubCategoryId,
                subCategory?.Name,
                item.LineItemTemplateId,
                item.Name,
                item.SortOrder,
                item.IsDefault));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> RenameLineItem(int id, [FromBody] RenameLineItemRequest request)
    {
        var userId = GetUserId();

        var item = await db.LineItems.FindAsync(id);
        if (item is null) return NotFound();
        if (item.UserId != userId) return Forbid();

        item.Name = request.Name;
        var subCategory = await ResolveSubCategoryAsync(userId, item.Tab, request.SubCategoryId, request.SubCategory);
        if (request.SubCategoryId is not null && subCategory is null)
            return BadRequest(new { error = "Invalid sub-category." });

        if (request.SubCategoryId is not null || request.SubCategory is not null)
        {
            item.SubCategory = subCategory?.Code ?? request.SubCategory;
            item.FinancialSubCategoryId = subCategory?.Id;
        }

        await db.SaveChangesAsync();

        return Ok(new LineItemDto(
            item.Id,
            item.Tab,
            item.SubCategory,
            item.FinancialSubCategoryId,
            subCategory?.Name,
            item.LineItemTemplateId,
            item.Name,
            item.SortOrder,
            item.IsDefault));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteLineItem(int id)
    {
        var userId = GetUserId();

        var item = await db.LineItems.FindAsync(id);
        if (item is null) return NotFound();
        if (item.UserId != userId) return Forbid();

        db.LineItems.Remove(item);
        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("copy-to-year")]
    public async Task<IActionResult> CopyToYear([FromBody] CopyToYearRequest request)
    {
        if (request.FromYear < 1900 || request.FromYear > 2100 ||
            request.ToYear < 1900   || request.ToYear > 2100)
            return BadRequest(new { error = "Invalid year." });

        if (request.FromYear == request.ToYear)
            return BadRequest(new { error = "FromYear and ToYear must be different." });

        var userId = GetUserId();

        var sourceItems = await db.LineItems
            .Where(l => l.UserId == userId && l.Year == request.FromYear)
            .OrderBy(l => l.SortOrder)
            .ToListAsync();

        if (sourceItems.Count == 0)
            return BadRequest(new { error = "No line items found for the source year." });

        var destItems = await db.LineItems
            .Where(l => l.UserId == userId && l.Year == request.ToYear)
            .ToListAsync();

        bool hasConflicts = destItems.Count > 0;

        // First call without mode: report conflicts
        if (hasConflicts && request.Mode is null)
        {
            return Conflict(new
            {
                hasConflicts = true,
                message      = $"ปี {request.ToYear} มีรายการอยู่แล้ว {destItems.Count} รายการ",
                count        = destItems.Count,
            });
        }

        if (hasConflicts && request.Mode == "replace")
        {
            db.LineItems.RemoveRange(destItems);
            await db.SaveChangesAsync();
            destItems.Clear();
        }

        // Build a set of (name, subCategory) already in dest for merge mode
        var existing = destItems
            .Select(l => (l.Name, l.SubCategory))
            .ToHashSet();

        var now = DateTime.UtcNow;
        var newItems = new List<LineItem>();

        foreach (var src in sourceItems)
        {
            if (hasConflicts && request.Mode == "merge" &&
                existing.Contains((src.Name, src.SubCategory)))
                continue;

            newItems.Add(new LineItem
            {
                UserId      = userId,
                Year        = request.ToYear,
                Tab         = src.Tab,
                SubCategory = src.SubCategory,
                FinancialSubCategoryId = src.FinancialSubCategoryId,
                LineItemTemplateId = src.LineItemTemplateId,
                Name        = src.Name,
                SortOrder   = src.SortOrder,
                IsDefault   = src.IsDefault,
                CreatedAt   = now,
            });
        }

        db.LineItems.AddRange(newItems);
        await db.SaveChangesAsync();

        return Ok(new { copied = newItems.Count });
    }

    private async Task<FinancialSubCategory?> ResolveSubCategoryAsync(
        string userId,
        string tab,
        int? subCategoryId,
        string? legacyCode)
    {
        if (subCategoryId is not null)
        {
            return await db.FinancialSubCategories
                .Include(s => s.Category)
                .FirstOrDefaultAsync(s => s.Id == subCategoryId
                                       && s.Category.Code == tab
                                       && (s.IsSystem || s.UserId == userId));
        }

        if (string.IsNullOrWhiteSpace(legacyCode))
            return null;

        return await db.FinancialSubCategories
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Category.Code == tab
                                   && s.Code == legacyCode
                                   && (s.IsSystem || s.UserId == userId));
    }
}
