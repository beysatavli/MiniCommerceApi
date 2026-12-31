using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MiniCommerce.Api.Migrations;

/// <inheritdoc />
public partial class _20261231080139_AddCouponSystem : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AppliedCouponCode",
            table: "Orders",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "DiscountAmount",
            table: "Orders",
            type: "numeric",
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.CreateTable(
            name: "Coupons",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Code = table.Column<string>(type: "text", nullable: false),
                DiscountPercentage = table.Column<int>(type: "integer", nullable: false),
                ExpirationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Coupons", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Coupons");

        migrationBuilder.DropColumn(
            name: "AppliedCouponCode",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "DiscountAmount",
            table: "Orders");
    }
}
