using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SP24MVCGroup01.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedClassLibrary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Business_Event_EventID",
                table: "Business");

            migrationBuilder.DropForeignKey(
                name: "FK_PromoRedemption_AspNetUsers_GUID",
                table: "PromoRedemption");

            migrationBuilder.DropTable(
                name: "BusinessSchedule");

            migrationBuilder.DropTable(
                name: "Menu");

            migrationBuilder.DropIndex(
                name: "IX_Business_EventID",
                table: "Business");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Event");

            migrationBuilder.DropColumn(
                name: "LocationDetails",
                table: "Event");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "Event");

            migrationBuilder.DropColumn(
                name: "EventID",
                table: "Business");

            migrationBuilder.RenameColumn(
                name: "GUID",
                table: "PromoRedemption",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_PromoRedemption_GUID",
                table: "PromoRedemption",
                newName: "IX_PromoRedemption_Id");

            migrationBuilder.RenameColumn(
                name: "CollegeColors",
                table: "College",
                newName: "TertiaryColor");

            migrationBuilder.AddColumn<int>(
                name: "BusinessID",
                table: "Review",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Id",
                table: "Review",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ReviewRating",
                table: "Review",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "AvailableDateTime",
                table: "Promotion",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDateTime",
                table: "Promotion",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "PromoAmount",
                table: "Promotion",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PromoUses",
                table: "Promotion",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "PromoRedemption",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "HashedRedemptionCode",
                table: "PromoRedemption",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsClaimed",
                table: "PromoRedemption",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDateTime",
                table: "Maintenance",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "MaintenanceStatus",
                table: "Maintenance",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "EventDetails",
                table: "Event",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AID",
                table: "Event",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BusinessID",
                table: "Event",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryColor",
                table: "College",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SecondaryColor",
                table: "College",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BusinessPhoneNumber",
                table: "Business",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "BusinessType",
                table: "Business",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CuisineType",
                table: "Business",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "MenuItem",
                columns: table => new
                {
                    MenuItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MenuItemType = table.Column<int>(type: "int", nullable: false),
                    MenuItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    Calories = table.Column<int>(type: "int", nullable: false),
                    MenuItemBytes = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    BusinessID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItem", x => x.MenuItemID);
                    table.ForeignKey(
                        name: "FK_MenuItem_Business_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "Business",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Order",
                columns: table => new
                {
                    OrderID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderTotal = table.Column<double>(type: "float", nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order", x => x.OrderID);
                    table.ForeignKey(
                        name: "FK_Order_AspNetUsers_Id",
                        column: x => x.Id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Order_Business_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "Business",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Schedule",
                columns: table => new
                {
                    ScheduleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    OpenTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    CloseTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    BusinessID = table.Column<int>(type: "int", nullable: true),
                    EventID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schedule", x => x.ScheduleID);
                    table.ForeignKey(
                        name: "FK_Schedule_Business_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "Business",
                        principalColumn: "BusinessID");
                    table.ForeignKey(
                        name: "FK_Schedule_Event_EventID",
                        column: x => x.EventID,
                        principalTable: "Event",
                        principalColumn: "EventID");
                });

            migrationBuilder.CreateTable(
                name: "PromoItem",
                columns: table => new
                {
                    PromoItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PromoID = table.Column<int>(type: "int", nullable: false),
                    MenuItemID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromoItem", x => x.PromoItemID);
                    table.ForeignKey(
                        name: "FK_PromoItem_MenuItem_MenuItemID",
                        column: x => x.MenuItemID,
                        principalTable: "MenuItem",
                        principalColumn: "MenuItemID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PromoItem_Promotion_PromoID",
                        column: x => x.PromoID,
                        principalTable: "Promotion",
                        principalColumn: "PromoID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "OrderItem",
                columns: table => new
                {
                    OrderItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Price = table.Column<double>(type: "float", nullable: false),
                    MenuItemID = table.Column<int>(type: "int", nullable: false),
                    OrderID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItem", x => x.OrderItemID);
                    table.ForeignKey(
                        name: "FK_OrderItem_MenuItem_MenuItemID",
                        column: x => x.MenuItemID,
                        principalTable: "MenuItem",
                        principalColumn: "MenuItemID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItem_Order_OrderID",
                        column: x => x.OrderID,
                        principalTable: "Order",
                        principalColumn: "OrderID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Review_BusinessID",
                table: "Review",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_Review_Id",
                table: "Review",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Event_AID",
                table: "Event",
                column: "AID");

            migrationBuilder.CreateIndex(
                name: "IX_Event_BusinessID",
                table: "Event",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItem_BusinessID",
                table: "MenuItem",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_Order_BusinessID",
                table: "Order",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_Order_Id",
                table: "Order",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_MenuItemID",
                table: "OrderItem",
                column: "MenuItemID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_OrderID",
                table: "OrderItem",
                column: "OrderID");

            migrationBuilder.CreateIndex(
                name: "IX_PromoItem_MenuItemID",
                table: "PromoItem",
                column: "MenuItemID");

            migrationBuilder.CreateIndex(
                name: "IX_PromoItem_PromoID",
                table: "PromoItem",
                column: "PromoID");

            migrationBuilder.CreateIndex(
                name: "IX_Schedule_BusinessID",
                table: "Schedule",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_Schedule_EventID",
                table: "Schedule",
                column: "EventID");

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
                name: "FK_PromoRedemption_AspNetUsers_Id",
                table: "PromoRedemption",
                column: "Id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_AspNetUsers_Id",
                table: "Review",
                column: "Id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Business_BusinessID",
                table: "Review",
                column: "BusinessID",
                principalTable: "Business",
                principalColumn: "BusinessID",
                onDelete: ReferentialAction.NoAction);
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
                name: "FK_PromoRedemption_AspNetUsers_Id",
                table: "PromoRedemption");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_AspNetUsers_Id",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Business_BusinessID",
                table: "Review");

            migrationBuilder.DropTable(
                name: "OrderItem");

            migrationBuilder.DropTable(
                name: "PromoItem");

            migrationBuilder.DropTable(
                name: "Schedule");

            migrationBuilder.DropTable(
                name: "Order");

            migrationBuilder.DropTable(
                name: "MenuItem");

            migrationBuilder.DropIndex(
                name: "IX_Review_BusinessID",
                table: "Review");

            migrationBuilder.DropIndex(
                name: "IX_Review_Id",
                table: "Review");

            migrationBuilder.DropIndex(
                name: "IX_Event_AID",
                table: "Event");

            migrationBuilder.DropIndex(
                name: "IX_Event_BusinessID",
                table: "Event");

            migrationBuilder.DropColumn(
                name: "BusinessID",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "ReviewRating",
                table: "Review");

            migrationBuilder.DropColumn(
                name: "AvailableDateTime",
                table: "Promotion");

            migrationBuilder.DropColumn(
                name: "ExpirationDateTime",
                table: "Promotion");

            migrationBuilder.DropColumn(
                name: "PromoAmount",
                table: "Promotion");

            migrationBuilder.DropColumn(
                name: "PromoUses",
                table: "Promotion");

            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "PromoRedemption");

            migrationBuilder.DropColumn(
                name: "HashedRedemptionCode",
                table: "PromoRedemption");

            migrationBuilder.DropColumn(
                name: "IsClaimed",
                table: "PromoRedemption");

            migrationBuilder.DropColumn(
                name: "CreationDateTime",
                table: "Maintenance");

            migrationBuilder.DropColumn(
                name: "MaintenanceStatus",
                table: "Maintenance");

            migrationBuilder.DropColumn(
                name: "AID",
                table: "Event");

            migrationBuilder.DropColumn(
                name: "BusinessID",
                table: "Event");

            migrationBuilder.DropColumn(
                name: "PrimaryColor",
                table: "College");

            migrationBuilder.DropColumn(
                name: "SecondaryColor",
                table: "College");

            migrationBuilder.DropColumn(
                name: "BusinessPhoneNumber",
                table: "Business");

            migrationBuilder.DropColumn(
                name: "BusinessType",
                table: "Business");

            migrationBuilder.DropColumn(
                name: "CuisineType",
                table: "Business");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "PromoRedemption",
                newName: "GUID");

            migrationBuilder.RenameIndex(
                name: "IX_PromoRedemption_Id",
                table: "PromoRedemption",
                newName: "IX_PromoRedemption_GUID");

            migrationBuilder.RenameColumn(
                name: "TertiaryColor",
                table: "College",
                newName: "CollegeColors");

            migrationBuilder.AddColumn<string>(
                name: "Rating",
                table: "Review",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "EventDetails",
                table: "Event",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Event",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "LocationDetails",
                table: "Event",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "Event",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "EventID",
                table: "Business",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BusinessSchedule",
                columns: table => new
                {
                    BSID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessID = table.Column<int>(type: "int", nullable: false),
                    CloseTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    OpenTime = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusinessSchedule", x => x.BSID);
                    table.ForeignKey(
                        name: "FK_BusinessSchedule_Business_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "Business",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Menu",
                columns: table => new
                {
                    MenuID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessID = table.Column<int>(type: "int", nullable: false),
                    MenuBytes = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    MenuName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menu", x => x.MenuID);
                    table.ForeignKey(
                        name: "FK_Menu_Business_BusinessID",
                        column: x => x.BusinessID,
                        principalTable: "Business",
                        principalColumn: "BusinessID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Business_EventID",
                table: "Business",
                column: "EventID");

            migrationBuilder.CreateIndex(
                name: "IX_BusinessSchedule_BusinessID",
                table: "BusinessSchedule",
                column: "BusinessID");

            migrationBuilder.CreateIndex(
                name: "IX_Menu_BusinessID",
                table: "Menu",
                column: "BusinessID");

            migrationBuilder.AddForeignKey(
                name: "FK_Business_Event_EventID",
                table: "Business",
                column: "EventID",
                principalTable: "Event",
                principalColumn: "EventID");

            migrationBuilder.AddForeignKey(
                name: "FK_PromoRedemption_AspNetUsers_GUID",
                table: "PromoRedemption",
                column: "GUID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
