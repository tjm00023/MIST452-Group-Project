using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP24MVCGroup01.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedBusinessToAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AID",
                table: "Business",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Business_AID",
                table: "Business",
                column: "AID");

            migrationBuilder.AddForeignKey(
                name: "FK_Business_Address_AID",
                table: "Business",
                column: "AID",
                principalTable: "Address",
                principalColumn: "AID",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Business_Address_AID",
                table: "Business");

            migrationBuilder.DropIndex(
                name: "IX_Business_AID",
                table: "Business");

            migrationBuilder.DropColumn(
                name: "AID",
                table: "Business");
        }
    }
}
