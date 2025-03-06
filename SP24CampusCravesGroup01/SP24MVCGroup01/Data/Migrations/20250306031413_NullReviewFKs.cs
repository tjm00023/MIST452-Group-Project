using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP24MVCGroup01.Data.Migrations
{
    /// <inheritdoc />
    public partial class NullReviewFKs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Review_Business_BusinessID",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Event_EventID",
                table: "Review");

            migrationBuilder.AlterColumn<int>(
                name: "EventID",
                table: "Review",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BusinessID",
                table: "Review",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Business_BusinessID",
                table: "Review",
                column: "BusinessID",
                principalTable: "Business",
                principalColumn: "BusinessID");

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Event_EventID",
                table: "Review",
                column: "EventID",
                principalTable: "Event",
                principalColumn: "EventID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Review_Business_BusinessID",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Event_EventID",
                table: "Review");

            migrationBuilder.AlterColumn<int>(
                name: "EventID",
                table: "Review",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BusinessID",
                table: "Review",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Business_BusinessID",
                table: "Review",
                column: "BusinessID",
                principalTable: "Business",
                principalColumn: "BusinessID",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Event_EventID",
                table: "Review",
                column: "EventID",
                principalTable: "Event",
                principalColumn: "EventID",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
