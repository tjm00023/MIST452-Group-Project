using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP24MVCGroup01.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedBusinessSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "BusinessSchedule");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "BusinessSchedule");

            migrationBuilder.AddColumn<TimeOnly>(
                name: "CloseTime",
                table: "BusinessSchedule",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AddColumn<int>(
                name: "DayOfWeek",
                table: "BusinessSchedule",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "OpenTime",
                table: "BusinessSchedule",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CloseTime",
                table: "BusinessSchedule");

            migrationBuilder.DropColumn(
                name: "DayOfWeek",
                table: "BusinessSchedule");

            migrationBuilder.DropColumn(
                name: "OpenTime",
                table: "BusinessSchedule");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "BusinessSchedule",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "BusinessSchedule",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
