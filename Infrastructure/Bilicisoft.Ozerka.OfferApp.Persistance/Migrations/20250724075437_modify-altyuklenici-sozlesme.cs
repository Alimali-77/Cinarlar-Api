using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class modifyaltyuklenicisozlesme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AvansKesintisiYuzde",
                table: "AltYukleniciSozlesmes",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "AvansTeminatTarihi",
                table: "AltYukleniciSozlesmes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AvansTutariYuzde",
                table: "AltYukleniciSozlesmes",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<byte>(
                name: "EnumAvansTeminatTuru",
                table: "AltYukleniciSozlesmes",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "EnumDovizTuru",
                table: "AltYukleniciSozlesmes",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "EnumKesinTeminatTuru",
                table: "AltYukleniciSozlesmes",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "EnumOdemeSekli",
                table: "AltYukleniciSozlesmes",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "EnumSozlesmeImzaDurumu",
                table: "AltYukleniciSozlesmes",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "IsinSuresiGun",
                table: "AltYukleniciSozlesmes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "KesinTeminatTarihi",
                table: "AltYukleniciSozlesmes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "KesinTeminatTutari",
                table: "AltYukleniciSozlesmes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "SozlesmeKonusu",
                table: "AltYukleniciSozlesmes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "YerTeslimTarihi",
                table: "AltYukleniciSozlesmes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciSozlesmes_SozlesmeNumarasi",
                table: "AltYukleniciSozlesmes",
                column: "SozlesmeNumarasi",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AltYukleniciSozlesmes_SozlesmeNumarasi",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "AvansKesintisiYuzde",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "AvansTeminatTarihi",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "AvansTutariYuzde",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "EnumAvansTeminatTuru",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "EnumDovizTuru",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "EnumKesinTeminatTuru",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "EnumOdemeSekli",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "EnumSozlesmeImzaDurumu",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "IsinSuresiGun",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "KesinTeminatTarihi",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "KesinTeminatTutari",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "SozlesmeKonusu",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropColumn(
                name: "YerTeslimTarihi",
                table: "AltYukleniciSozlesmes");
        }
    }
}
