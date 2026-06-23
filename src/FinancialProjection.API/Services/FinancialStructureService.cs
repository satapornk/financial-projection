using Microsoft.EntityFrameworkCore;
using FinancialProjection.API.Data;
using FinancialProjection.API.DTOs;
using FinancialProjection.API.Models;

namespace FinancialProjection.API.Services;

public class FinancialStructureService(AppDbContext db)
{
    private static readonly SemaphoreSlim EnsureLock = new(1, 1);

    private sealed record CategorySeed(string Code, string Name, int SortOrder);
    private sealed record SubCategorySeed(string CategoryCode, string Code, string Name, int SortOrder);
    private sealed record TemplateSeed(string CategoryCode, string? SubCategoryCode, string Name, int SortOrder);

    private static readonly CategorySeed[] CategorySeeds =
    [
        new("Income", "Income", 1),
        new("Expenses", "Expenses", 2),
        new("Assets", "Assets", 3),
        new("Debts", "Debts", 4),
    ];

    private static readonly SubCategorySeed[] SubCategorySeeds =
    [
        new("Income", "Fixed", "Active", 1),
        new("Income", "Variable", "Passive", 2),
        new("Expenses", "Fixed", "Fixed", 1),
        new("Expenses", "Variable", "Variable", 2),
        new("Expenses", "Investment", "Investment", 3),
        new("Expenses", "Saving", "Saving", 4),
    ];

    private static readonly TemplateSeed[] TemplateSeeds =
    [
        new("Income", "Fixed", "เงินเดือน", 1),
        new("Income", "Fixed", "Bonus", 2),
        new("Income", "Variable", "Freelance", 3),
        new("Income", "Variable", "ดอกเบี้ย/เงินปันผล", 4),
        new("Expenses", "Fixed", "ค่าเช่า/ผ่อนบ้าน", 1),
        new("Expenses", "Fixed", "ค่าผ่อนรถ", 2),
        new("Expenses", "Fixed", "ค่าประกัน", 3),
        new("Expenses", "Fixed", "ค่าโทรศัพท์/internet", 4),
        new("Expenses", "Variable", "ค่าอาหาร", 5),
        new("Expenses", "Variable", "ค่าเดินทาง", 6),
        new("Expenses", "Variable", "ค่าสังสรรค์", 7),
        new("Expenses", "Variable", "ค่าใช้จ่ายอื่นๆ", 8),
        new("Expenses", "Investment", "หุ้น", 9),
        new("Expenses", "Investment", "กองทุน", 10),
        new("Expenses", "Investment", "RMF/SSF", 11),
        new("Expenses", "Saving", "เงินออม", 12),
        new("Assets", null, "เงินสด/ออมทรัพย์", 1),
        new("Assets", null, "กองทุน/หุ้น", 2),
        new("Assets", null, "อสังหาริมทรัพย์", 3),
        new("Debts", null, "หนี้บัตรเครดิต", 1),
        new("Debts", null, "สินเชื่อรถยนต์", 2),
        new("Debts", null, "สินเชื่อบ้าน", 3),
    ];

    public async Task EnsureSystemStructureAsync()
    {
        await EnsureLock.WaitAsync();
        try
        {
            var now = DateTime.UtcNow;

            foreach (var seed in CategorySeeds)
            {
                var category = await db.FinancialCategories.FirstOrDefaultAsync(c => c.Code == seed.Code);
                if (category is null)
                {
                    db.FinancialCategories.Add(new FinancialCategory
                    {
                        Code = seed.Code,
                        Name = seed.Name,
                        SortOrder = seed.SortOrder,
                        IsSystem = true,
                    });
                }
                else
                {
                    category.Name = seed.Name;
                    category.SortOrder = seed.SortOrder;
                    category.IsSystem = true;
                }
            }

            await db.SaveChangesAsync();

            var categories = await db.FinancialCategories.ToDictionaryAsync(c => c.Code);

            foreach (var seed in SubCategorySeeds)
            {
                var category = categories[seed.CategoryCode];
                var sub = await db.FinancialSubCategories
                    .FirstOrDefaultAsync(s => s.CategoryId == category.Id && s.UserId == null && s.Code == seed.Code);

                if (sub is null)
                {
                    db.FinancialSubCategories.Add(new FinancialSubCategory
                    {
                        CategoryId = category.Id,
                        Code = seed.Code,
                        Name = seed.Name,
                        SortOrder = seed.SortOrder,
                        IsSystem = true,
                        CreatedAt = now,
                    });
                }
                else
                {
                    sub.Name = seed.Name;
                    sub.SortOrder = seed.SortOrder;
                    sub.IsSystem = true;
                }
            }

            await db.SaveChangesAsync();

            var subCategories = await db.FinancialSubCategories
                .Where(s => s.UserId == null)
                .ToListAsync();

            foreach (var seed in TemplateSeeds)
            {
                var category = categories[seed.CategoryCode];
                var subCategoryId = seed.SubCategoryCode is null
                    ? (int?)null
                    : subCategories.First(s => s.CategoryId == category.Id && s.Code == seed.SubCategoryCode).Id;

                var template = await db.LineItemTemplates
                    .FirstOrDefaultAsync(t => t.CategoryId == category.Id
                                           && t.UserId == null
                                           && t.Name == seed.Name
                                           && t.SubCategoryId == subCategoryId);

                if (template is null)
                {
                    db.LineItemTemplates.Add(new LineItemTemplate
                    {
                        CategoryId = category.Id,
                        SubCategoryId = subCategoryId,
                        Name = seed.Name,
                        SortOrder = seed.SortOrder,
                        IsSystem = true,
                        CreatedAt = now,
                    });
                }
                else
                {
                    template.SortOrder = seed.SortOrder;
                    template.IsSystem = true;
                }
            }

            await db.SaveChangesAsync();
        }
        finally
        {
            EnsureLock.Release();
        }
    }

    public async Task<List<FinancialCategoryDto>> GetCategoriesAsync()
    {
        await EnsureSystemStructureAsync();

        return await db.FinancialCategories
            .OrderBy(c => c.SortOrder)
            .Select(c => new FinancialCategoryDto(c.Id, c.Code, c.Name, c.SortOrder, c.IsSystem))
            .ToListAsync();
    }

    public async Task<List<FinancialSubCategoryDto>> GetSubCategoriesAsync(string userId, string? categoryCode)
    {
        await EnsureSystemStructureAsync();

        var query = db.FinancialSubCategories
            .Include(s => s.Category)
            .Where(s => s.IsSystem || s.UserId == userId);

        if (!string.IsNullOrWhiteSpace(categoryCode))
            query = query.Where(s => s.Category.Code == categoryCode);

        return await query
            .OrderBy(s => s.Category.SortOrder)
            .ThenBy(s => s.SortOrder)
            .ThenBy(s => s.Id)
            .Select(s => new FinancialSubCategoryDto(
                s.Id,
                s.CategoryId,
                s.Category.Code,
                s.Code,
                s.Name,
                s.SortOrder,
                s.IsSystem))
            .ToListAsync();
    }

    public async Task<FinancialSubCategoryDto?> CreateSubCategoryAsync(string userId, CreateFinancialSubCategoryRequest request)
    {
        await EnsureSystemStructureAsync();

        var category = await GetCategoryAsync(request.CategoryCode);
        if (category is null) return null;

        var sortOrder = await db.FinancialSubCategories
            .Where(s => s.CategoryId == category.Id && (s.IsSystem || s.UserId == userId))
            .MaxAsync(s => (int?)s.SortOrder) + 1 ?? 1;

        var sub = new FinancialSubCategory
        {
            CategoryId = category.Id,
            UserId = userId,
            Code = $"User-{Guid.NewGuid():N}",
            Name = request.Name.Trim(),
            SortOrder = sortOrder,
            IsSystem = false,
            CreatedAt = DateTime.UtcNow,
        };

        db.FinancialSubCategories.Add(sub);
        await db.SaveChangesAsync();

        return new FinancialSubCategoryDto(sub.Id, category.Id, category.Code, sub.Code, sub.Name, sub.SortOrder, sub.IsSystem);
    }

    public async Task<FinancialSubCategoryDto?> UpdateSubCategoryAsync(string userId, int id, UpdateFinancialSubCategoryRequest request)
    {
        await EnsureSystemStructureAsync();

        var sub = await db.FinancialSubCategories
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sub is null || sub.IsSystem || sub.UserId != userId)
            return null;

        sub.Name = request.Name.Trim();

        var linkedLineItems = await db.LineItems
            .Where(l => l.UserId == userId && l.Year == request.Year && l.FinancialSubCategoryId == sub.Id)
            .ToListAsync();

        foreach (var item in linkedLineItems)
            item.SubCategory = sub.Code;

        await db.SaveChangesAsync();

        return new FinancialSubCategoryDto(sub.Id, sub.CategoryId, sub.Category.Code, sub.Code, sub.Name, sub.SortOrder, sub.IsSystem);
    }

    public async Task<bool> DeleteSubCategoryAsync(string userId, int id, int year)
    {
        var sub = await db.FinancialSubCategories.FirstOrDefaultAsync(s => s.Id == id);
        if (sub is null || sub.IsSystem || sub.UserId != userId)
            return false;

        var hasTemplate = await db.LineItemTemplates.AnyAsync(t => t.SubCategoryId == id);
        var hasEntries = await db.LineItems
            .AnyAsync(l => l.UserId == userId
                        && l.FinancialSubCategoryId == id
                        && l.MonthlyEntries.Any(e => e.Amount != 0 || e.Note != null));

        if (hasTemplate || hasEntries)
            return false;

        var lineItems = await db.LineItems
            .Where(l => l.UserId == userId && l.Year == year && l.FinancialSubCategoryId == id)
            .ToListAsync();

        db.LineItems.RemoveRange(lineItems);
        db.FinancialSubCategories.Remove(sub);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<List<LineItemTemplateDto>> GetTemplatesAsync(string userId, string? categoryCode)
    {
        await EnsureSystemStructureAsync();

        var disabledIds = await db.DisabledSystemLineItemTemplates
            .Where(d => d.UserId == userId)
            .Select(d => d.LineItemTemplateId)
            .ToListAsync();

        var query = db.LineItemTemplates
            .Include(t => t.Category)
            .Include(t => t.SubCategory)
            .Where(t => t.IsSystem || t.UserId == userId);

        if (!string.IsNullOrWhiteSpace(categoryCode))
            query = query.Where(t => t.Category.Code == categoryCode);

        return await query
            .OrderBy(t => t.Category.SortOrder)
            .ThenBy(t => t.SubCategory == null ? 999 : t.SubCategory.SortOrder)
            .ThenBy(t => t.SortOrder)
            .ThenBy(t => t.Id)
            .Select(t => new LineItemTemplateDto(
                t.Id,
                t.CategoryId,
                t.Category.Code,
                t.SubCategoryId,
                t.SubCategory == null ? null : t.SubCategory.Name,
                t.Name,
                t.SortOrder,
                t.IsSystem,
                !t.IsSystem || !disabledIds.Contains(t.Id)))
            .ToListAsync();
    }

    public async Task<LineItemTemplateDto?> CreateTemplateAsync(string userId, CreateLineItemTemplateRequest request)
    {
        await EnsureSystemStructureAsync();

        var category = await GetCategoryAsync(request.CategoryCode);
        if (category is null) return null;

        var subCategory = await GetVisibleSubCategoryAsync(userId, request.SubCategoryId, category.Id);
        if (request.SubCategoryId is not null && subCategory is null) return null;

        var sortOrder = await db.LineItemTemplates
            .Where(t => t.CategoryId == category.Id && (t.IsSystem || t.UserId == userId))
            .MaxAsync(t => (int?)t.SortOrder) + 1 ?? 1;

        var template = new LineItemTemplate
        {
            CategoryId = category.Id,
            SubCategoryId = subCategory?.Id,
            UserId = userId,
            Name = request.Name.Trim(),
            SortOrder = sortOrder,
            IsSystem = false,
            CreatedAt = DateTime.UtcNow,
        };

        db.LineItemTemplates.Add(template);
        await db.SaveChangesAsync();

        await SyncTemplateToYearAsync(userId, template.Id, request.Year);

        return new LineItemTemplateDto(
            template.Id,
            category.Id,
            category.Code,
            template.SubCategoryId,
            subCategory?.Name,
            template.Name,
            template.SortOrder,
            template.IsSystem,
            true);
    }

    public async Task<LineItemTemplateDto?> UpdateTemplateAsync(string userId, int id, UpdateLineItemTemplateRequest request)
    {
        await EnsureSystemStructureAsync();

        var template = await db.LineItemTemplates
            .Include(t => t.Category)
            .Include(t => t.SubCategory)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (template is null || template.IsSystem || template.UserId != userId)
            return null;

        var subCategory = await GetVisibleSubCategoryAsync(userId, request.SubCategoryId, template.CategoryId);
        if (request.SubCategoryId is not null && subCategory is null) return null;

        template.Name = request.Name.Trim();
        template.SubCategoryId = subCategory?.Id;

        var linkedLineItems = await db.LineItems
            .Where(l => l.UserId == userId && l.Year == request.Year && l.LineItemTemplateId == template.Id)
            .ToListAsync();

        foreach (var item in linkedLineItems)
        {
            item.Name = template.Name;
            item.FinancialSubCategoryId = template.SubCategoryId;
            item.SubCategory = subCategory?.Code;
        }

        await db.SaveChangesAsync();
        await SyncTemplateToYearAsync(userId, template.Id, request.Year);

        return new LineItemTemplateDto(
            template.Id,
            template.CategoryId,
            template.Category.Code,
            template.SubCategoryId,
            subCategory?.Name,
            template.Name,
            template.SortOrder,
            template.IsSystem,
            true);
    }

    public async Task<bool> DeleteTemplateAsync(string userId, int id, int year)
    {
        var template = await db.LineItemTemplates.FirstOrDefaultAsync(t => t.Id == id);
        if (template is null || template.IsSystem || template.UserId != userId)
            return false;

        var removableItems = await GetLinkedLineItemsWithoutData(userId, year, template)
            .ToListAsync();

        db.LineItems.RemoveRange(removableItems);
        db.LineItemTemplates.Remove(template);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleSystemTemplateAsync(string userId, int id, ToggleLineItemTemplateRequest request)
    {
        await EnsureSystemStructureAsync();

        var template = await db.LineItemTemplates
            .Include(t => t.Category)
            .Include(t => t.SubCategory)
            .FirstOrDefaultAsync(t => t.Id == id && t.IsSystem);

        if (template is null) return false;

        var disabled = await db.DisabledSystemLineItemTemplates
            .FirstOrDefaultAsync(d => d.UserId == userId && d.LineItemTemplateId == id);

        if (request.Enabled)
        {
            if (disabled is not null)
                db.DisabledSystemLineItemTemplates.Remove(disabled);

            await db.SaveChangesAsync();
            await SyncTemplateToYearAsync(userId, id, request.Year);
            return true;
        }

        if (disabled is null)
        {
            db.DisabledSystemLineItemTemplates.Add(new DisabledSystemLineItemTemplate
            {
                UserId = userId,
                LineItemTemplateId = id,
                CreatedAt = DateTime.UtcNow,
            });
        }

        var removableItems = await GetLinkedLineItemsWithoutData(userId, request.Year, template)
            .ToListAsync();

        db.LineItems.RemoveRange(removableItems);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<int> SyncYearAsync(string userId, int year)
    {
        await EnsureSystemStructureAsync();

        var disabledIds = await db.DisabledSystemLineItemTemplates
            .Where(d => d.UserId == userId)
            .Select(d => d.LineItemTemplateId)
            .ToListAsync();

        var templates = await db.LineItemTemplates
            .Include(t => t.Category)
            .Include(t => t.SubCategory)
            .Where(t => (t.IsSystem && !disabledIds.Contains(t.Id)) || t.UserId == userId)
            .ToListAsync();

        var added = 0;
        foreach (var template in templates)
            added += await SyncTemplateToYearAsync(userId, template.Id, year);

        return added;
    }

    public async Task<int> SyncTemplateToYearAsync(string userId, int templateId, int year)
    {
        var template = await db.LineItemTemplates
            .Include(t => t.Category)
            .Include(t => t.SubCategory)
            .FirstOrDefaultAsync(t => t.Id == templateId);

        if (template is null || (!template.IsSystem && template.UserId != userId))
            return 0;

        var legacySubCategory = template.SubCategory?.Code;

        var exists = await db.LineItems.AnyAsync(l =>
            l.UserId == userId &&
            l.Year == year &&
            l.Tab == template.Category.Code &&
            (l.LineItemTemplateId == template.Id ||
             (l.LineItemTemplateId == null &&
              l.Name == template.Name &&
              l.SubCategory == legacySubCategory)));

        if (exists) return 0;

        var sortOrder = await db.LineItems
            .Where(l => l.UserId == userId && l.Year == year && l.Tab == template.Category.Code)
            .MaxAsync(l => (int?)l.SortOrder) + 1 ?? template.SortOrder;

        db.LineItems.Add(new LineItem
        {
            UserId = userId,
            Year = year,
            Tab = template.Category.Code,
            SubCategory = legacySubCategory,
            FinancialSubCategoryId = template.SubCategoryId,
            LineItemTemplateId = template.Id,
            Name = template.Name,
            SortOrder = sortOrder,
            IsDefault = template.IsSystem,
            CreatedAt = DateTime.UtcNow,
        });

        await db.SaveChangesAsync();
        return 1;
    }

    private async Task<FinancialCategory?> GetCategoryAsync(string code) =>
        await db.FinancialCategories.FirstOrDefaultAsync(c => c.Code == code);

    private async Task<FinancialSubCategory?> GetVisibleSubCategoryAsync(string userId, int? id, int categoryId)
    {
        if (id is null) return null;

        return await db.FinancialSubCategories
            .FirstOrDefaultAsync(s => s.Id == id
                                   && s.CategoryId == categoryId
                                   && (s.IsSystem || s.UserId == userId));
    }

    private IQueryable<LineItem> GetLinkedLineItemsWithoutData(string userId, int year, LineItemTemplate template)
    {
        var legacySubCategory = template.SubCategory?.Code;

        return db.LineItems
            .Where(l => l.UserId == userId
                     && l.Year == year
                     && l.Tab == template.Category.Code
                     && (l.LineItemTemplateId == template.Id ||
                         (l.LineItemTemplateId == null &&
                          l.Name == template.Name &&
                          l.SubCategory == legacySubCategory))
                     && !l.MonthlyEntries.Any(e => e.Amount != 0 || e.Note != null));
    }
}
