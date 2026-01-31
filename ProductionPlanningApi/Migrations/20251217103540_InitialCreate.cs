using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductionPlanningApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductionForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RevisionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevisionNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InquiryNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProductionStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProductionEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    QuantityPerPallet = table.Column<int>(type: "int", nullable: true),
                    Range = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProductionQuantity = table.Column<int>(type: "int", nullable: true),
                    MachineCondition = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MoldCount = table.Column<int>(type: "int", nullable: true),
                    ColorCount = table.Column<int>(type: "int", nullable: true),
                    PalletCount = table.Column<int>(type: "int", nullable: true),
                    ProductRates = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PackagePhase = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PackageDiameter = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TotalTemperature = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Packaging = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SpecialEquipment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ApprovedSpecifications = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PreparationTime = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    GoodPeriod = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Guidance = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ColoringInspectionGuidance = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BabakSignature = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SubmissionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PlanningSignature = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PlanningSignatureDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    QualityControlSignature = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    QualityControlSignatureDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DailySchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionFormId = table.Column<int>(type: "int", nullable: false),
                    DayNumber = table.Column<int>(type: "int", nullable: false),
                    DayName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProductionAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StartTime = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    EndTime = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailySchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailySchedules_ProductionForms_ProductionFormId",
                        column: x => x.ProductionFormId,
                        principalTable: "ProductionForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailySchedules_ProductionFormId_DayNumber",
                table: "DailySchedules",
                columns: new[] { "ProductionFormId", "DayNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionForms_CreatedDate",
                table: "ProductionForms",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionForms_FormNumber",
                table: "ProductionForms",
                column: "FormNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailySchedules");

            migrationBuilder.DropTable(
                name: "ProductionForms");
        }
    }
}
