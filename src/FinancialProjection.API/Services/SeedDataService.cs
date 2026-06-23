using FinancialProjection.API.Data;

namespace FinancialProjection.API.Services;

public class SeedDataService(AppDbContext db, FinancialStructureService financialStructureService)
{
    /// <summary>
    /// Seeds default line items for a user+year if none exist yet.
    /// Call this when GET /lineitems returns no items.
    /// </summary>
    public async Task SeedIfEmptyAsync(string userId, int year)
    {
        var hasAny = db.LineItems.Any(l => l.UserId == userId && l.Year == year);
        if (hasAny) return;

        await financialStructureService.SyncYearAsync(userId, year);
    }
}
