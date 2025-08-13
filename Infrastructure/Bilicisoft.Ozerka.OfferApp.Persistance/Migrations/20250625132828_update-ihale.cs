using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class updateihale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "IsinNiteligi",
                table: "Ihales",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "IsinAdi",
                table: "Ihales",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "IhaleyiYapanIdare",
                table: "Ihales",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "EKAPIKN",
                table: "Ihales",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CalisilmayanDonemAraligi",
                table: "Ihales",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<decimal>(
                name: "AvanYuzdesi",
                table: "Ihales",
                type: "decimal(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "EnumOrtakDurumu",
                table: "Ihales",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<decimal>(
                name: "FiyatFarkiYuzdesi",
                table: "Ihales",
                type: "decimal(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IhaleKayitNo",
                table: "Ihales",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ItirazSikayetBedeli",
                table: "Ihales",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "YapilacagiYer",
                table: "Ihales",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Ihales_IhaleKayitNo",
                table: "Ihales",
                column: "IhaleKayitNo");

            migrationBuilder.CreateIndex(
                name: "IX_Ihales_IhaleTarihi",
                table: "Ihales",
                column: "IhaleTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_Ihales_ProjeId_IhaleTarihi",
                table: "Ihales",
                columns: new[] { "ProjeId", "IhaleTarihi" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ihales_IhaleKayitNo",
                table: "Ihales");

            migrationBuilder.DropIndex(
                name: "IX_Ihales_IhaleTarihi",
                table: "Ihales");

            migrationBuilder.DropIndex(
                name: "IX_Ihales_ProjeId_IhaleTarihi",
                table: "Ihales");

            migrationBuilder.DropColumn(
                name: "AvanYuzdesi",
                table: "Ihales");

            migrationBuilder.DropColumn(
                name: "EnumOrtakDurumu",
                table: "Ihales");

            migrationBuilder.DropColumn(
                name: "FiyatFarkiYuzdesi",
                table: "Ihales");

            migrationBuilder.DropColumn(
                name: "IhaleKayitNo",
                table: "Ihales");

            migrationBuilder.DropColumn(
                name: "ItirazSikayetBedeli",
                table: "Ihales");

            migrationBuilder.DropColumn(
                name: "YapilacagiYer",
                table: "Ihales");

            migrationBuilder.AlterColumn<string>(
                name: "IsinNiteligi",
                table: "Ihales",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "IsinAdi",
                table: "Ihales",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "IhaleyiYapanIdare",
                table: "Ihales",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<string>(
                name: "EKAPIKN",
                table: "Ihales",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "CalisilmayanDonemAraligi",
                table: "Ihales",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
