using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP24MVCGroup01.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedToIncludeNewClasses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EventID",
                table: "Business",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CollegeID",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CollegeStudent_CollegeID",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "College",
                columns: table => new
                {
                    CollegeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CollegeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CollegeColors = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_College", x => x.CollegeID);
                    table.ForeignKey(
                        name: "FK_College_Address_AID",
                        column: x => x.AID,
                        principalTable: "Address",
                        principalColumn: "AID",
                        onDelete: ReferentialAction.Cascade);
                });
            // Check on Cascade onDelete for DeletePromotion
            migrationBuilder.CreateTable(
                name: "Promotion",
                columns: table => new
                {
                    PromoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PromoTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PromoDetails = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promotion", x => x.PromoID);
                    table.ForeignKey(
                        name: "FK_Promotion_Business_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "Business",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Event",
                columns: table => new
                {
                    EventID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LocationDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EventDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CollegeID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Event", x => x.EventID);
                    table.ForeignKey(
                        name: "FK_Event_College_CollegeID",
                        column: x => x.CollegeID,
                        principalTable: "College",
                        principalColumn: "CollegeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PromoRedemption",
                columns: table => new
                {
                    PromoRedemptionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GUID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PromoID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromoRedemption", x => x.PromoRedemptionID);
                    table.ForeignKey(
                        name: "FK_PromoRedemption_AspNetUsers_GUID",
                        column: x => x.GUID,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PromoRedemption_Promotion_PromoID",
                        column: x => x.PromoID,
                        principalTable: "Promotion",
                        principalColumn: "PromoID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Review",
                columns: table => new
                {
                    ReviewID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rating = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReviewMessage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReviewDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EventID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Review", x => x.ReviewID);
                    table.ForeignKey(
                        name: "FK_Review_Event_EventID",
                        column: x => x.EventID,
                        principalTable: "Event",
                        principalColumn: "EventID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Business_EventID",
                table: "Business",
                column: "EventID");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_CollegeID",
                table: "AspNetUsers",
                column: "CollegeID");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_CollegeStudent_CollegeID",
                table: "AspNetUsers",
                column: "CollegeStudent_CollegeID");

            migrationBuilder.CreateIndex(
                name: "IX_College_AID",
                table: "College",
                column: "AID");

            migrationBuilder.CreateIndex(
                name: "IX_Event_CollegeID",
                table: "Event",
                column: "CollegeID");

            migrationBuilder.CreateIndex(
                name: "IX_PromoRedemption_GUID",
                table: "PromoRedemption",
                column: "GUID");

            migrationBuilder.CreateIndex(
                name: "IX_PromoRedemption_PromoID",
                table: "PromoRedemption",
                column: "PromoID");

            migrationBuilder.CreateIndex(
                name: "IX_Promotion_BusinessID",
                table: "Promotion",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_Review_EventID",
                table: "Review",
                column: "EventID");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_College_CollegeID",
                table: "AspNetUsers",
                column: "CollegeID",
                principalTable: "College",
                principalColumn: "CollegeID",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_College_CollegeStudent_CollegeID",
                table: "AspNetUsers",
                column: "CollegeStudent_CollegeID",
                principalTable: "College",
                principalColumn: "CollegeID",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Business_Event_EventID",
                table: "Business",
                column: "EventID",
                principalTable: "Event",
                principalColumn: "EventID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_College_CollegeID",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_College_CollegeStudent_CollegeID",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Business_Event_EventID",
                table: "Business");

            migrationBuilder.DropTable(
                name: "PromoRedemption");

            migrationBuilder.DropTable(
                name: "Review");

            migrationBuilder.DropTable(
                name: "Promotion");

            migrationBuilder.DropTable(
                name: "Event");

            migrationBuilder.DropTable(
                name: "College");

            migrationBuilder.DropIndex(
                name: "IX_Business_EventID",
                table: "Business");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_CollegeID",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_CollegeStudent_CollegeID",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "EventID",
                table: "Business");

            migrationBuilder.DropColumn(
                name: "CollegeID",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CollegeStudent_CollegeID",
                table: "AspNetUsers");
        }
    }
}
