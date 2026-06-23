using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinancialProjection.API.Migrations
{
    /// <inheritdoc />
    public partial class AddFinancialStructureUniqueness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ;WITH SubDedup AS (
                    SELECT
                        Id,
                        KeepId = MIN(Id) OVER (
                            PARTITION BY CategoryId, COALESCE(UserId, N'__SYSTEM__'), Code
                        )
                    FROM FinancialSubCategories
                )
                UPDATE lit
                SET SubCategoryId = d.KeepId
                FROM LineItemTemplates lit
                INNER JOIN SubDedup d ON lit.SubCategoryId = d.Id
                WHERE d.Id <> d.KeepId;

                ;WITH SubDedup AS (
                    SELECT
                        Id,
                        KeepId = MIN(Id) OVER (
                            PARTITION BY CategoryId, COALESCE(UserId, N'__SYSTEM__'), Code
                        )
                    FROM FinancialSubCategories
                )
                UPDATE li
                SET FinancialSubCategoryId = d.KeepId
                FROM LineItems li
                INNER JOIN SubDedup d ON li.FinancialSubCategoryId = d.Id
                WHERE d.Id <> d.KeepId;

                ;WITH SubDedup AS (
                    SELECT
                        Id,
                        KeepId = MIN(Id) OVER (
                            PARTITION BY CategoryId, COALESCE(UserId, N'__SYSTEM__'), Code
                        )
                    FROM FinancialSubCategories
                )
                DELETE sc
                FROM FinancialSubCategories sc
                INNER JOIN SubDedup d ON sc.Id = d.Id
                WHERE d.Id <> d.KeepId;

                ;WITH TemplateDedup AS (
                    SELECT
                        Id,
                        KeepId = MIN(Id) OVER (
                            PARTITION BY CategoryId, COALESCE(UserId, N'__SYSTEM__'), ISNULL(SubCategoryId, -1), Name
                        )
                    FROM LineItemTemplates
                )
                UPDATE li
                SET LineItemTemplateId = d.KeepId
                FROM LineItems li
                INNER JOIN TemplateDedup d ON li.LineItemTemplateId = d.Id
                WHERE d.Id <> d.KeepId;

                ;WITH TemplateDedup AS (
                    SELECT
                        Id,
                        KeepId = MIN(Id) OVER (
                            PARTITION BY CategoryId, COALESCE(UserId, N'__SYSTEM__'), ISNULL(SubCategoryId, -1), Name
                        )
                    FROM LineItemTemplates
                )
                DELETE disabled
                FROM DisabledSystemLineItemTemplates disabled
                INNER JOIN TemplateDedup d ON disabled.LineItemTemplateId = d.Id
                WHERE d.Id <> d.KeepId
                  AND EXISTS (
                      SELECT 1
                      FROM DisabledSystemLineItemTemplates existing
                      WHERE existing.UserId = disabled.UserId
                        AND existing.LineItemTemplateId = d.KeepId
                  );

                ;WITH TemplateDedup AS (
                    SELECT
                        Id,
                        KeepId = MIN(Id) OVER (
                            PARTITION BY CategoryId, COALESCE(UserId, N'__SYSTEM__'), ISNULL(SubCategoryId, -1), Name
                        )
                    FROM LineItemTemplates
                )
                UPDATE disabled
                SET LineItemTemplateId = d.KeepId
                FROM DisabledSystemLineItemTemplates disabled
                INNER JOIN TemplateDedup d ON disabled.LineItemTemplateId = d.Id
                WHERE d.Id <> d.KeepId;

                ;WITH TemplateDedup AS (
                    SELECT
                        Id,
                        KeepId = MIN(Id) OVER (
                            PARTITION BY CategoryId, COALESCE(UserId, N'__SYSTEM__'), ISNULL(SubCategoryId, -1), Name
                        )
                    FROM LineItemTemplates
                )
                DELETE template
                FROM LineItemTemplates template
                INNER JOIN TemplateDedup d ON template.Id = d.Id
                WHERE d.Id <> d.KeepId;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_LineItemTemplates_System_Category_Name_Flat",
                table: "LineItemTemplates",
                columns: new[] { "CategoryId", "Name" },
                unique: true,
                filter: "[UserId] IS NULL AND [SubCategoryId] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LineItemTemplates_System_Category_Sub_Name",
                table: "LineItemTemplates",
                columns: new[] { "CategoryId", "SubCategoryId", "Name" },
                unique: true,
                filter: "[UserId] IS NULL AND [SubCategoryId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LineItemTemplates_User_Category_Name_Flat",
                table: "LineItemTemplates",
                columns: new[] { "CategoryId", "UserId", "Name" },
                unique: true,
                filter: "[UserId] IS NOT NULL AND [SubCategoryId] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FinancialSubCategories_System_Category_Code",
                table: "FinancialSubCategories",
                columns: new[] { "CategoryId", "Code" },
                unique: true,
                filter: "[UserId] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LineItemTemplates_System_Category_Name_Flat",
                table: "LineItemTemplates");

            migrationBuilder.DropIndex(
                name: "IX_LineItemTemplates_System_Category_Sub_Name",
                table: "LineItemTemplates");

            migrationBuilder.DropIndex(
                name: "IX_LineItemTemplates_User_Category_Name_Flat",
                table: "LineItemTemplates");

            migrationBuilder.DropIndex(
                name: "IX_FinancialSubCategories_System_Category_Code",
                table: "FinancialSubCategories");
        }
    }
}
