using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinancialProjection.API.Migrations
{
    /// <inheritdoc />
    public partial class AddFinancialStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FinancialSubCategoryId",
                table: "LineItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LineItemTemplateId",
                table: "LineItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FinancialCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FinancialSubCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialSubCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinancialSubCategories_FinancialCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "FinancialCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FinancialSubCategories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LineItemTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SubCategoryId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LineItemTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LineItemTemplates_FinancialCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "FinancialCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LineItemTemplates_FinancialSubCategories_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "FinancialSubCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LineItemTemplates_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DisabledSystemLineItemTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    LineItemTemplateId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisabledSystemLineItemTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DisabledSystemLineItemTemplates_LineItemTemplates_LineItemTemplateId",
                        column: x => x.LineItemTemplateId,
                        principalTable: "LineItemTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DisabledSystemLineItemTemplates_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LineItems_FinancialSubCategoryId",
                table: "LineItems",
                column: "FinancialSubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_LineItems_LineItemTemplateId",
                table: "LineItems",
                column: "LineItemTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_DisabledSystemLineItemTemplates_LineItemTemplateId",
                table: "DisabledSystemLineItemTemplates",
                column: "LineItemTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_DisabledSystemLineItemTemplates_UserId_LineItemTemplateId",
                table: "DisabledSystemLineItemTemplates",
                columns: new[] { "UserId", "LineItemTemplateId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinancialCategories_Code",
                table: "FinancialCategories",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinancialSubCategories_CategoryId_UserId_Code",
                table: "FinancialSubCategories",
                columns: new[] { "CategoryId", "UserId", "Code" },
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FinancialSubCategories_UserId",
                table: "FinancialSubCategories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_LineItemTemplates_CategoryId_UserId_Name_SubCategoryId",
                table: "LineItemTemplates",
                columns: new[] { "CategoryId", "UserId", "Name", "SubCategoryId" },
                unique: true,
                filter: "[UserId] IS NOT NULL AND [SubCategoryId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LineItemTemplates_SubCategoryId",
                table: "LineItemTemplates",
                column: "SubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_LineItemTemplates_UserId",
                table: "LineItemTemplates",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_LineItems_FinancialSubCategories_FinancialSubCategoryId",
                table: "LineItems",
                column: "FinancialSubCategoryId",
                principalTable: "FinancialSubCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LineItems_LineItemTemplates_LineItemTemplateId",
                table: "LineItems",
                column: "LineItemTemplateId",
                principalTable: "LineItemTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LineItems_FinancialSubCategories_FinancialSubCategoryId",
                table: "LineItems");

            migrationBuilder.DropForeignKey(
                name: "FK_LineItems_LineItemTemplates_LineItemTemplateId",
                table: "LineItems");

            migrationBuilder.DropTable(
                name: "DisabledSystemLineItemTemplates");

            migrationBuilder.DropTable(
                name: "LineItemTemplates");

            migrationBuilder.DropTable(
                name: "FinancialSubCategories");

            migrationBuilder.DropTable(
                name: "FinancialCategories");

            migrationBuilder.DropIndex(
                name: "IX_LineItems_FinancialSubCategoryId",
                table: "LineItems");

            migrationBuilder.DropIndex(
                name: "IX_LineItems_LineItemTemplateId",
                table: "LineItems");

            migrationBuilder.DropColumn(
                name: "FinancialSubCategoryId",
                table: "LineItems");

            migrationBuilder.DropColumn(
                name: "LineItemTemplateId",
                table: "LineItems");
        }
    }
}
