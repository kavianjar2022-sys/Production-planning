using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductionPlanningApi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFormHeaderFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductionForms_FormNumber",
                table: "ProductionForms");

            migrationBuilder.DropIndex(
                name: "IX_ProductionDeviationForms_FormNumber",
                table: "ProductionDeviationForms");

            migrationBuilder.DropIndex(
                name: "IX_LineChangeAnnouncementForms_FormNumber",
                table: "LineChangeAnnouncementForms");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentControlForms_FormNumber",
                table: "EquipmentControlForms");

            migrationBuilder.DropColumn(
                name: "FormNumber",
                table: "ProductionForms");

            migrationBuilder.DropColumn(
                name: "RevisionDate",
                table: "ProductionForms");

            migrationBuilder.DropColumn(
                name: "RevisionNumber",
                table: "ProductionForms");

            migrationBuilder.DropColumn(
                name: "FormNumber",
                table: "ProductionDeviationForms");

            migrationBuilder.DropColumn(
                name: "RevisionDate",
                table: "ProductionDeviationForms");

            migrationBuilder.DropColumn(
                name: "RevisionNumber",
                table: "ProductionDeviationForms");

            migrationBuilder.DropColumn(
                name: "FormNumber",
                table: "LineChangeAnnouncementForms");

            migrationBuilder.DropColumn(
                name: "RevisionDate",
                table: "LineChangeAnnouncementForms");

            migrationBuilder.DropColumn(
                name: "RevisionNumber",
                table: "LineChangeAnnouncementForms");

            migrationBuilder.DropColumn(
                name: "FormNumber",
                table: "EquipmentControlForms");

            migrationBuilder.DropColumn(
                name: "RevisionDate",
                table: "EquipmentControlForms");

            migrationBuilder.DropColumn(
                name: "RevisionNumber",
                table: "EquipmentControlForms");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FormNumber",
                table: "ProductionForms",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RevisionDate",
                table: "ProductionForms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevisionNumber",
                table: "ProductionForms",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FormNumber",
                table: "ProductionDeviationForms",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RevisionDate",
                table: "ProductionDeviationForms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevisionNumber",
                table: "ProductionDeviationForms",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FormNumber",
                table: "LineChangeAnnouncementForms",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RevisionDate",
                table: "LineChangeAnnouncementForms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevisionNumber",
                table: "LineChangeAnnouncementForms",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FormNumber",
                table: "EquipmentControlForms",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RevisionDate",
                table: "EquipmentControlForms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RevisionNumber",
                table: "EquipmentControlForms",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionForms_FormNumber",
                table: "ProductionForms",
                column: "FormNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionDeviationForms_FormNumber",
                table: "ProductionDeviationForms",
                column: "FormNumber");

            migrationBuilder.CreateIndex(
                name: "IX_LineChangeAnnouncementForms_FormNumber",
                table: "LineChangeAnnouncementForms",
                column: "FormNumber");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentControlForms_FormNumber",
                table: "EquipmentControlForms",
                column: "FormNumber");
        }
    }
}
