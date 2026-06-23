using FinancialProjection.API.Data;
using FinancialProjection.API.Services;
using Microsoft.EntityFrameworkCore;

namespace FinancialProjection.Tests;

public class LineItemSeedTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly SeedDataService _svc;
    private readonly FinancialStructureService _structureSvc;
    private const string UserId = "test-user-1";
    private const int Year = 2025;

    public LineItemSeedTests()
    {
        var opts = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(opts);
        _structureSvc = new FinancialStructureService(_db);
        _svc = new SeedDataService(_db, _structureSvc);
    }

    public void Dispose() => _db.Dispose();

    // ------------------------------------------------------------------
    // Total count
    // ------------------------------------------------------------------

    [Fact]
    public async Task Seed_Creates22DefaultItems()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var count = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year);
        Assert.Equal(22, count);
    }

    // ------------------------------------------------------------------
    // Per-tab counts
    // ------------------------------------------------------------------

    [Fact]
    public async Task Seed_Income_Has4Items()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var count = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year && l.Tab == "Income");
        Assert.Equal(4, count);
    }

    [Fact]
    public async Task Seed_Expenses_Has12Items()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var count = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year && l.Tab == "Expenses");
        Assert.Equal(12, count);
    }

    [Fact]
    public async Task Seed_Assets_Has3Items()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var count = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year && l.Tab == "Assets");
        Assert.Equal(3, count);
    }

    [Fact]
    public async Task Seed_Debts_Has3Items()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var count = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year && l.Tab == "Debts");
        Assert.Equal(3, count);
    }

    // ------------------------------------------------------------------
    // Sub-category breakdown for Expenses
    // ------------------------------------------------------------------

    [Fact]
    public async Task Seed_Expenses_Fixed_Has4Items()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var count = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year
                                            && l.Tab == "Expenses" && l.SubCategory == "Fixed");
        Assert.Equal(4, count);
    }

    [Fact]
    public async Task Seed_Expenses_Variable_Has4Items()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var count = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year
                                            && l.Tab == "Expenses" && l.SubCategory == "Variable");
        Assert.Equal(4, count);
    }

    [Fact]
    public async Task Seed_Expenses_Investment_Has3Items()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var count = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year
                                            && l.Tab == "Expenses" && l.SubCategory == "Investment");
        Assert.Equal(3, count);
    }

    [Fact]
    public async Task Seed_Expenses_Saving_Has1Item()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var count = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year
                                            && l.Tab == "Expenses" && l.SubCategory == "Saving");
        Assert.Equal(1, count);
    }

    // ------------------------------------------------------------------
    // Specific item names (spot-check each tab)
    // ------------------------------------------------------------------

    [Fact]
    public async Task Seed_Income_ContainsExpectedNames()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var names = _db.LineItems
            .Where(l => l.UserId == UserId && l.Year == Year && l.Tab == "Income")
            .Select(l => l.Name)
            .ToHashSet();

        Assert.Contains("เงินเดือน", names);
        Assert.Contains("Bonus", names);
        Assert.Contains("Freelance", names);
        Assert.Contains("ดอกเบี้ย/เงินปันผล", names);
    }

    [Fact]
    public async Task Seed_Assets_ContainsExpectedNames()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var names = _db.LineItems
            .Where(l => l.UserId == UserId && l.Year == Year && l.Tab == "Assets")
            .Select(l => l.Name)
            .ToHashSet();

        Assert.Contains("เงินสด/ออมทรัพย์", names);
        Assert.Contains("กองทุน/หุ้น", names);
        Assert.Contains("อสังหาริมทรัพย์", names);
    }

    [Fact]
    public async Task Seed_Debts_ContainsExpectedNames()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var names = _db.LineItems
            .Where(l => l.UserId == UserId && l.Year == Year && l.Tab == "Debts")
            .Select(l => l.Name)
            .ToHashSet();

        Assert.Contains("หนี้บัตรเครดิต", names);
        Assert.Contains("สินเชื่อรถยนต์", names);
        Assert.Contains("สินเชื่อบ้าน", names);
    }

    // ------------------------------------------------------------------
    // IsDefault flag
    // ------------------------------------------------------------------

    [Fact]
    public async Task Seed_AllItemsAreMarkedIsDefault()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var hasNonDefault = _db.LineItems
            .Any(l => l.UserId == UserId && l.Year == Year && !l.IsDefault);
        Assert.False(hasNonDefault);
    }

    [Fact]
    public async Task Seed_LinksItemsToSystemTemplates()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var hasUnlinkedDefault = _db.LineItems
            .Any(l => l.UserId == UserId && l.Year == Year && l.IsDefault && l.LineItemTemplateId == null);

        Assert.False(hasUnlinkedDefault);
    }

    // ------------------------------------------------------------------
    // Idempotency
    // ------------------------------------------------------------------

    [Fact]
    public async Task Seed_IsIdempotent_DoesNotDuplicateOnSecondCall()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);
        await _svc.SeedIfEmptyAsync(UserId, Year); // second call should be no-op

        var count = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year);
        Assert.Equal(22, count);
    }

    [Fact]
    public async Task Seed_DoesNotAffectOtherYears()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var countOtherYear = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year + 1);
        Assert.Equal(0, countOtherYear);
    }

    [Fact]
    public async Task Seed_DoesNotAffectOtherUsers()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);

        var countOtherUser = _db.LineItems.Count(l => l.UserId == "other-user" && l.Year == Year);
        Assert.Equal(0, countOtherUser);
    }

    [Fact]
    public async Task UserTemplate_SyncsMissingItemIntoSelectedYear()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);
        var before = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year && l.Tab == "Expenses");

        var fixedSubcat = _db.FinancialSubCategories
            .Single(s => s.Code == "Fixed" && s.Category.Code == "Expenses" && s.IsSystem);

        await _structureSvc.CreateTemplateAsync(UserId, new("Expenses", fixedSubcat.Id, "ค่าเรียนลูก", Year));

        var after = _db.LineItems.Count(l => l.UserId == UserId && l.Year == Year && l.Tab == "Expenses");
        var created = _db.LineItems.Single(l => l.UserId == UserId && l.Year == Year && l.Name == "ค่าเรียนลูก");

        Assert.Equal(before + 1, after);
        Assert.False(created.IsDefault);
        Assert.NotNull(created.LineItemTemplateId);
    }

    [Fact]
    public async Task UserTemplate_RenameUpdatesLinkedLineItemWithoutRemovingEntries()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);
        var fixedSubcat = _db.FinancialSubCategories
            .Single(s => s.Code == "Fixed" && s.Category.Code == "Expenses" && s.IsSystem);

        var template = await _structureSvc.CreateTemplateAsync(UserId, new("Expenses", fixedSubcat.Id, "ค่าเรียนลูก", Year));
        var lineItem = _db.LineItems.Single(l => l.LineItemTemplateId == template!.Id);
        _db.MonthlyEntries.Add(new()
        {
            LineItemId = lineItem.Id,
            Month = 1,
            Amount = 12000m,
            Note = "January",
            UpdatedAt = DateTime.UtcNow,
        });
        await _db.SaveChangesAsync();

        await _structureSvc.UpdateTemplateAsync(UserId, template!.Id, new("ค่าเทอมลูก", fixedSubcat.Id, Year));

        var updated = _db.LineItems.Single(l => l.Id == lineItem.Id);
        var entry = _db.MonthlyEntries.Single(e => e.LineItemId == lineItem.Id);

        Assert.Equal("ค่าเทอมลูก", updated.Name);
        Assert.Equal(12000m, entry.Amount);
        Assert.Equal("January", entry.Note);
    }

    [Fact]
    public async Task DisableSystemTemplate_RemovesLinkedLineItemOnlyWhenItHasNoEntries()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);
        var template = _db.LineItemTemplates.Single(t => t.Name == "Bonus" && t.IsSystem);
        var lineItem = _db.LineItems.Single(l => l.LineItemTemplateId == template.Id && l.UserId == UserId);

        var disabled = await _structureSvc.ToggleSystemTemplateAsync(UserId, template.Id, new(false, Year));

        Assert.True(disabled);
        Assert.DoesNotContain(_db.LineItems, l => l.Id == lineItem.Id);
    }

    [Fact]
    public async Task DisableSystemTemplate_KeepsLinkedLineItemWhenItHasEntries()
    {
        await _svc.SeedIfEmptyAsync(UserId, Year);
        var template = _db.LineItemTemplates.Single(t => t.Name == "Bonus" && t.IsSystem);
        var lineItem = _db.LineItems.Single(l => l.LineItemTemplateId == template.Id && l.UserId == UserId);
        _db.MonthlyEntries.Add(new()
        {
            LineItemId = lineItem.Id,
            Month = 1,
            Amount = 1000m,
            UpdatedAt = DateTime.UtcNow,
        });
        await _db.SaveChangesAsync();

        var disabled = await _structureSvc.ToggleSystemTemplateAsync(UserId, template.Id, new(false, Year));

        Assert.True(disabled);
        Assert.Contains(_db.LineItems, l => l.Id == lineItem.Id);
    }
}
