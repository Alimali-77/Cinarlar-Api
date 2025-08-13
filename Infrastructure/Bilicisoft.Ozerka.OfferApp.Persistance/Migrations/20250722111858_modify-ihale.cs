using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class modifyihale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FiyatFarkiYuzdesi",
                table: "Ihales");

            migrationBuilder.RenameColumn(
                name: "YapilacagiYer",
                table: "Ihales",
                newName: "IsinYeri");

            migrationBuilder.AlterColumn<string>(
                name: "YillikOdenekDilimleri",
                table: "Ihales",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "ToplamInsaatAlaniM2",
                table: "Ihales",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "Ihales",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "IhaleyiYapanIdare",
                table: "Ihales",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EklemeTarih",
                table: "Ihales",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<byte>(
                name: "Durum",
                table: "Ihales",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AddColumn<string>(
                name: "BenzerIsGrubu",
                table: "Ihales",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "IsDeneyimOrani",
                table: "Ihales",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 100.0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Kur",
                table: "Ihales",
                type: "decimal(10,4)",
                precision: 10,
                scale: 4,
                nullable: false,
                defaultValue: 1.0m);

            migrationBuilder.CreateIndex(
                name: "IX_Ihales_Durum",
                table: "Ihales",
                column: "Durum");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ihales_Durum",
                table: "Ihales");

            migrationBuilder.DropColumn(
                name: "BenzerIsGrubu",
                table: "Ihales");

            migrationBuilder.DropColumn(
                name: "IsDeneyimOrani",
                table: "Ihales");

            migrationBuilder.DropColumn(
                name: "Kur",
                table: "Ihales");

            migrationBuilder.RenameColumn(
                name: "IsinYeri",
                table: "Ihales",
                newName: "YapilacagiYer");

            migrationBuilder.AlterColumn<string>(
                name: "YillikOdenekDilimleri",
                table: "Ihales",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<decimal>(
                name: "ToplamInsaatAlaniM2",
                table: "Ihales",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "Ihales",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "IhaleyiYapanIdare",
                table: "Ihales",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EklemeTarih",
                table: "Ihales",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<byte>(
                name: "Durum",
                table: "Ihales",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldDefaultValue: (byte)0);

            migrationBuilder.AddColumn<decimal>(
                name: "FiyatFarkiYuzdesi",
                table: "Ihales",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);
        }
    }
}
