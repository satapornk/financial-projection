using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FinancialProjection.API.DTOs;
using FinancialProjection.API.Services;

namespace FinancialProjection.API.Controllers;

[ApiController]
[Route("api/v1/financial-structure")]
[Authorize]
public class FinancialStructureController(FinancialStructureService service) : ControllerBase
{
    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException();

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await service.GetCategoriesAsync();
        return Ok(categories);
    }

    [HttpGet("subcategories")]
    public async Task<IActionResult> GetSubCategories([FromQuery] string? categoryCode = null)
    {
        var userId = GetUserId();
        var subCategories = await service.GetSubCategoriesAsync(userId, categoryCode);
        return Ok(subCategories);
    }

    [HttpPost("subcategories")]
    public async Task<IActionResult> CreateSubCategory([FromBody] CreateFinancialSubCategoryRequest request)
    {
        var userId = GetUserId();
        var result = await service.CreateSubCategoryAsync(userId, request);
        return result is null ? BadRequest(new { error = "Invalid category." }) : Ok(result);
    }

    [HttpPut("subcategories/{id:int}")]
    public async Task<IActionResult> UpdateSubCategory(int id, [FromBody] UpdateFinancialSubCategoryRequest request)
    {
        var userId = GetUserId();
        var result = await service.UpdateSubCategoryAsync(userId, id, request);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("subcategories/{id:int}")]
    public async Task<IActionResult> DeleteSubCategory(int id, [FromQuery] int year)
    {
        var userId = GetUserId();
        var deleted = await service.DeleteSubCategoryAsync(userId, id, year);
        return deleted ? NoContent() : Conflict(new { error = "Sub-category cannot be deleted." });
    }

    [HttpGet("template-items")]
    public async Task<IActionResult> GetTemplateItems([FromQuery] string? categoryCode = null)
    {
        var userId = GetUserId();
        var templates = await service.GetTemplatesAsync(userId, categoryCode);
        return Ok(templates);
    }

    [HttpPost("template-items")]
    public async Task<IActionResult> CreateTemplateItem([FromBody] CreateLineItemTemplateRequest request)
    {
        var userId = GetUserId();
        var result = await service.CreateTemplateAsync(userId, request);
        return result is null ? BadRequest(new { error = "Invalid template item." }) : Ok(result);
    }

    [HttpPut("template-items/{id:int}")]
    public async Task<IActionResult> UpdateTemplateItem(int id, [FromBody] UpdateLineItemTemplateRequest request)
    {
        var userId = GetUserId();
        var result = await service.UpdateTemplateAsync(userId, id, request);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("template-items/{id:int}")]
    public async Task<IActionResult> DeleteTemplateItem(int id, [FromQuery] int year)
    {
        var userId = GetUserId();
        var deleted = await service.DeleteTemplateAsync(userId, id, year);
        return deleted ? NoContent() : Conflict(new { error = "Template item cannot be deleted." });
    }

    [HttpPost("template-items/{id:int}/toggle")]
    public async Task<IActionResult> ToggleTemplateItem(int id, [FromBody] ToggleLineItemTemplateRequest request)
    {
        var userId = GetUserId();
        var ok = await service.ToggleSystemTemplateAsync(userId, id, request);
        return ok ? Ok(new { enabled = request.Enabled }) : NotFound();
    }

    [HttpPost("sync-year")]
    public async Task<IActionResult> SyncYear([FromQuery] int year)
    {
        if (year < 1900 || year > 2100)
            return BadRequest(new { error = "Invalid year." });

        var userId = GetUserId();
        var added = await service.SyncYearAsync(userId, year);
        return Ok(new { added });
    }
}
