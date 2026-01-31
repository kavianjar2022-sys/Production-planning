using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductionPlanningApi.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionDeviationForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionDeviationForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RevisionNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    RevisionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FormDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    PlanningExpertSignature = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FactoryManagementSignature = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionDeviationForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductionDeviationDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionDeviationFormId = table.Column<int>(type: "int", nullable: false),
                    ProductionPlanNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProductCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: true),
                    LineNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NominalQuantity = table.Column<int>(type: "int", nullable: true),
                    DeviationFromConfirmedProduction = table.Column<int>(type: "int", nullable: true),
                    DeviationReasons = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PlannedDays = table.Column<int>(type: "int", nullable: true),
                    ActualProductionDays = table.Column<int>(type: "int", nullable: true),
                    DeviationFromPlannedDays = table.Column<int>(type: "int", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionDeviationDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionDeviationDetails_ProductionDeviationForms_ProductionDeviationFormId",
                        column: x => x.ProductionDeviationFormId,
                        principalTable: "ProductionDeviationForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionDeviationDetails_LineNumber",
                table: "ProductionDeviationDetails",
                column: "LineNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionDeviationDetails_ProductionDeviationFormId_DisplayOrder",
                table: "ProductionDeviationDetails",
                columns: new[] { "ProductionDeviationFormId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionDeviationForms_FormDate",
                table: "ProductionDeviationForms",
                column: "FormDate");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionDeviationForms_FormNumber",
                table: "ProductionDeviationForms",
                column: "FormNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionDeviationForms_Number",
                table: "ProductionDeviationForms",
                column: "Number");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionDeviationDetails");

            migrationBuilder.DropTable(
                name: "ProductionDeviationForms");
        }
    }
}
