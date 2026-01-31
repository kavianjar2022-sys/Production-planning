using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductionPlanningApi.Migrations
{
    /// <inheritdoc />
    public partial class AddEquipmentControlForm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EquipmentControlForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RevisionNumber = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    RevisionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FormDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InquiryNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LineNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductId = table.Column<int>(type: "int", nullable: true),
                    ProductCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OrderQuantity = table.Column<int>(type: "int", nullable: true),
                    WarehouseControlDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuidanceControlDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MachineInspectionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateAndName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MachineBuildDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FirstLineControlFirst = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FirstLineControlSecond = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EBIKeys = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    HeadGauger = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Rollers = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PlasticCutter = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ColdHandBase = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsTestMapAvailable = table.Column<bool>(type: "bit", nullable: true),
                    TestMapNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PlanningExpertSignature = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PlanningExpertSignatureDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    QCSupervisorSignature = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    QCSupervisorSignatureDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DesignSupervisorSignature = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DesignSupervisorSignatureDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManagementSignature = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ManagementSignatureDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PackagingManagerSignature = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PackagingManagerSignatureDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentControlForms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LineEquipments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EquipmentControlFormId = table.Column<int>(type: "int", nullable: false),
                    EquipmentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    AvailableQuantity = table.Column<int>(type: "int", nullable: true),
                    SupplyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LineEquipments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LineEquipments_EquipmentControlForms_EquipmentControlFormId",
                        column: x => x.EquipmentControlFormId,
                        principalTable: "EquipmentControlForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PackagingEquipments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EquipmentControlFormId = table.Column<int>(type: "int", nullable: false),
                    EquipmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: true),
                    AvailableQuantity = table.Column<int>(type: "int", nullable: true),
                    SupplyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackagingEquipments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackagingEquipments_EquipmentControlForms_EquipmentControlFormId",
                        column: x => x.EquipmentControlFormId,
                        principalTable: "EquipmentControlForms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentControlForms_CreatedDate",
                table: "EquipmentControlForms",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentControlForms_FormNumber",
                table: "EquipmentControlForms",
                column: "FormNumber");

            migrationBuilder.CreateIndex(
                name: "IX_LineEquipments_EquipmentControlFormId_DisplayOrder",
                table: "LineEquipments",
                columns: new[] { "EquipmentControlFormId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_PackagingEquipments_EquipmentControlFormId_DisplayOrder",
                table: "PackagingEquipments",
                columns: new[] { "EquipmentControlFormId", "DisplayOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LineEquipments");

            migrationBuilder.DropTable(
                name: "PackagingEquipments");

            migrationBuilder.DropTable(
                name: "EquipmentControlForms");
        }
    }
}
