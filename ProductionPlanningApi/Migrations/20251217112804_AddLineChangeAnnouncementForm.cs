using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductionPlanningApi.Migrations
{
    /// <inheritdoc />
    public partial class AddLineChangeAnnouncementForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LineChangeAnnouncementForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RevisionNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    RevisionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FormDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Addressee = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    PlanningManagerSignature = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FactoryManagerSignature = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LineChangeAnnouncementForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LineChangeDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LineChangeAnnouncementFormId = table.Column<int>(type: "int", nullable: false),
                    LineNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CurrentProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CurrentProductCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CurrentProductId = table.Column<int>(type: "int", nullable: true),
                    NextProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NextProductCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NextProductId = table.Column<int>(type: "int", nullable: true),
                    AverageProductionPerShift = table.Column<int>(type: "int", nullable: true),
                    RemainingProduction = table.Column<int>(type: "int", nullable: true),
                    LineChangeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LineChangeTime = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LineChangeDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LineChangeDetails_LineChangeAnnouncementForms_LineChangeAnnouncementFormId",
                        column: x => x.LineChangeAnnouncementFormId,
                        principalTable: "LineChangeAnnouncementForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LineChangeAnnouncementForms_FormDate",
                table: "LineChangeAnnouncementForms",
                column: "FormDate");

            migrationBuilder.CreateIndex(
                name: "IX_LineChangeAnnouncementForms_FormNumber",
                table: "LineChangeAnnouncementForms",
                column: "FormNumber");

            migrationBuilder.CreateIndex(
                name: "IX_LineChangeAnnouncementForms_Number",
                table: "LineChangeAnnouncementForms",
                column: "Number");

            migrationBuilder.CreateIndex(
                name: "IX_LineChangeDetails_LineChangeAnnouncementFormId_DisplayOrder",
                table: "LineChangeDetails",
                columns: new[] { "LineChangeAnnouncementFormId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_LineChangeDetails_LineNumber",
                table: "LineChangeDetails",
                column: "LineNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LineChangeDetails");

            migrationBuilder.DropTable(
                name: "LineChangeAnnouncementForms");
        }
    }
}
