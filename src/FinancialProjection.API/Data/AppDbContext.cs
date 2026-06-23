using Microsoft.EntityFrameworkCore;
using FinancialProjection.API.Models;

namespace FinancialProjection.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ApplicationUser> Users { get; set; }
    public DbSet<FinancialCategory> FinancialCategories { get; set; }
    public DbSet<FinancialSubCategory> FinancialSubCategories { get; set; }
    public DbSet<LineItemTemplate> LineItemTemplates { get; set; }
    public DbSet<DisabledSystemLineItemTemplate> DisabledSystemLineItemTemplates { get; set; }
    public DbSet<LineItem> LineItems { get; set; }
    public DbSet<MonthlyEntry> MonthlyEntries { get; set; }
    public DbSet<ProjectionSettings> ProjectionSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ApplicationUser
        modelBuilder.Entity<ApplicationUser>(e =>
        {
            e.ToTable("Users");
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.GoogleId).IsUnique();
            e.Property(u => u.Email).HasMaxLength(256).IsRequired();
            e.Property(u => u.DisplayName).HasMaxLength(100);
            e.Property(u => u.GoogleId).HasMaxLength(100);
            e.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        // Financial structure
        modelBuilder.Entity<FinancialCategory>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasIndex(c => c.Code).IsUnique();
            e.Property(c => c.Code).HasMaxLength(20).IsRequired();
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<FinancialSubCategory>(e =>
        {
            e.HasKey(s => s.Id);
            e.HasIndex(s => new { s.CategoryId, s.UserId, s.Code }).IsUnique();
            e.HasIndex(s => new { s.CategoryId, s.Code })
             .IsUnique()
             .HasFilter("[UserId] IS NULL")
             .HasDatabaseName("IX_FinancialSubCategories_System_Category_Code");
            e.Property(s => s.UserId).HasMaxLength(450);
            e.Property(s => s.Code).HasMaxLength(60).IsRequired();
            e.Property(s => s.Name).HasMaxLength(100).IsRequired();
            e.Property(s => s.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            e.HasOne(s => s.Category)
             .WithMany(c => c.SubCategories)
             .HasForeignKey(s => s.CategoryId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.User)
             .WithMany()
             .HasForeignKey(s => s.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LineItemTemplate>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasIndex(t => new { t.CategoryId, t.UserId, t.Name, t.SubCategoryId }).IsUnique();
            e.HasIndex(t => new { t.CategoryId, t.SubCategoryId, t.Name })
             .IsUnique()
             .HasFilter("[UserId] IS NULL AND [SubCategoryId] IS NOT NULL")
             .HasDatabaseName("IX_LineItemTemplates_System_Category_Sub_Name");
            e.HasIndex(t => new { t.CategoryId, t.Name })
             .IsUnique()
             .HasFilter("[UserId] IS NULL AND [SubCategoryId] IS NULL")
             .HasDatabaseName("IX_LineItemTemplates_System_Category_Name_Flat");
            e.HasIndex(t => new { t.CategoryId, t.UserId, t.Name })
             .IsUnique()
             .HasFilter("[UserId] IS NOT NULL AND [SubCategoryId] IS NULL")
             .HasDatabaseName("IX_LineItemTemplates_User_Category_Name_Flat");
            e.Property(t => t.UserId).HasMaxLength(450);
            e.Property(t => t.Name).HasMaxLength(100).IsRequired();
            e.Property(t => t.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            e.HasOne(t => t.Category)
             .WithMany(c => c.LineItemTemplates)
             .HasForeignKey(t => t.CategoryId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(t => t.SubCategory)
             .WithMany(s => s.LineItemTemplates)
             .HasForeignKey(t => t.SubCategoryId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(t => t.User)
             .WithMany()
             .HasForeignKey(t => t.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DisabledSystemLineItemTemplate>(e =>
        {
            e.HasKey(d => d.Id);
            e.HasIndex(d => new { d.UserId, d.LineItemTemplateId }).IsUnique();
            e.Property(d => d.UserId).HasMaxLength(450).IsRequired();
            e.Property(d => d.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            e.HasOne(d => d.User)
             .WithMany()
             .HasForeignKey(d => d.UserId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(d => d.LineItemTemplate)
             .WithMany(t => t.DisabledForUsers)
             .HasForeignKey(d => d.LineItemTemplateId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // LineItem
        modelBuilder.Entity<LineItem>(e =>
        {
            e.HasKey(l => l.Id);
            e.HasIndex(l => new { l.UserId, l.Year }).HasDatabaseName("IX_LineItems_User_Year");
            e.HasIndex(l => l.FinancialSubCategoryId);
            e.HasIndex(l => l.LineItemTemplateId);
            e.Property(l => l.Tab).HasMaxLength(20).IsRequired();
            e.Property(l => l.SubCategory).HasMaxLength(30);
            e.Property(l => l.Name).HasMaxLength(100).IsRequired();
            e.Property(l => l.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            e.HasOne(l => l.User)
             .WithMany(u => u.LineItems)
             .HasForeignKey(l => l.UserId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(l => l.FinancialSubCategory)
             .WithMany(s => s.LineItems)
             .HasForeignKey(l => l.FinancialSubCategoryId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(l => l.LineItemTemplate)
             .WithMany(t => t.LineItems)
             .HasForeignKey(l => l.LineItemTemplateId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // MonthlyEntry
        modelBuilder.Entity<MonthlyEntry>(e =>
        {
            e.HasKey(m => m.Id);
            e.HasIndex(m => new { m.LineItemId, m.Month }).IsUnique();
            e.Property(m => m.Amount).HasColumnType("decimal(18,2)");
            e.Property(m => m.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            e.HasOne(m => m.LineItem)
             .WithMany(l => l.MonthlyEntries)
             .HasForeignKey(m => m.LineItemId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ProjectionSettings
        modelBuilder.Entity<ProjectionSettings>(e =>
        {
            e.HasKey(p => p.Id);
            e.HasIndex(p => p.UserId).IsUnique();
            e.Property(p => p.AnnualReturnRate).HasColumnType("decimal(5,4)");
            e.Property(p => p.InflationRate).HasColumnType("decimal(5,4)");
            e.Property(p => p.MonthlySavings).HasColumnType("decimal(18,2)");
            e.Property(p => p.AnnualSalaryGrowth).HasColumnType("decimal(5,4)");
            e.Property(p => p.OneTimeExpensePerYear).HasColumnType("decimal(18,2)");
            e.Property(p => p.GoalTargetAmount).HasColumnType("decimal(18,2)");
            e.Property(p => p.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            e.HasOne(p => p.User)
             .WithOne(u => u.ProjectionSettings)
             .HasForeignKey<ProjectionSettings>(p => p.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
