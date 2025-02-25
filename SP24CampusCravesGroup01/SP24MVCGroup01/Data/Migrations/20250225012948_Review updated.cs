using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP24MVCGroup01.Data.Migrations
{
    /// <inheritdoc />
    public partial class Reviewupdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BusinessID",
                table: "Review",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "GUID",
                table: "Review",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Review_BusinessID",
                table: "Review",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_Review_GUID",
                table: "Review",
                column: "GUID");

            migrationBuilder.AddForeignKey(
                name: "FK_Review_AspNetUsers_GUID",
                table: "Review",
                column: "GUID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Business_BusinessID",
                table: "Review",
                column: "BusinessID",
                principalTable: "Business",
                principalColumn: "BusinessID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Review_AspNetUsers_GUID",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Business_BusinessID",
                table: "Review");

            migrationBuilder.DropIndex(
                name: "IX_Review_BusinessID",
                table: "Review");

            migrationBuilder.DropIndex(
                name: "IX_Review_GUID",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "BusinessID",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "GUID",
                table: "Review");
        }
    }
}
