using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP24MVCGroup01.Data.Migrations
{
    /// <inheritdoc />
    public partial class NullEventFKs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Event_Address_AID",
                table: "Event");

            migrationBuilder.DropForeignKey(
                name: "FK_Event_Business_BusinessID",
                table: "Event");

            migrationBuilder.DropForeignKey(
                name: "FK_Event_College_CollegeID",
                table: "Event");

            migrationBuilder.AlterColumn<int>(
                name: "CollegeID",
                table: "Event",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BusinessID",
                table: "Event",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "AID",
                table: "Event",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Event_Address_AID",
                table: "Event",
                column: "AID",
                principalTable: "Address",
                principalColumn: "AID");

            migrationBuilder.AddForeignKey(
                name: "FK_Event_Business_BusinessID",
                table: "Event",
                column: "BusinessID",
                principalTable: "Business",
                principalColumn: "BusinessID");

            migrationBuilder.AddForeignKey(
                name: "FK_Event_College_CollegeID",
                table: "Event",
                column: "CollegeID",
                principalTable: "College",
                principalColumn: "CollegeID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Event_Address_AID",
                table: "Event");

            migrationBuilder.DropForeignKey(
                name: "FK_Event_Business_BusinessID",
                table: "Event");

            migrationBuilder.DropForeignKey(
                name: "FK_Event_College_CollegeID",
                table: "Event");

            migrationBuilder.AlterColumn<int>(
                name: "CollegeID",
                table: "Event",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BusinessID",
                table: "Event",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AID",
                table: "Event",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Event_Address_AID",
                table: "Event",
                column: "AID",
                principalTable: "Address",
                principalColumn: "AID",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Event_Business_BusinessID",
                table: "Event",
                column: "BusinessID",
                principalTable: "Business",
                principalColumn: "BusinessID",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Event_College_CollegeID",
                table: "Event",
                column: "CollegeID",
                principalTable: "College",
                principalColumn: "CollegeID",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
