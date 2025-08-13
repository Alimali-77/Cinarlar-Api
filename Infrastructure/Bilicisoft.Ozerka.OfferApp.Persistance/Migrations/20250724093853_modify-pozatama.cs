using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class modifypozatama : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AltYukleniciPozAtama_PozMetraj_Unique",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.AddColumn<DateTime>(
                name: "AtamaTarihi",
                table: "AltYukleniciPozAtamas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "KalanMiktar",
                table: "AltYukleniciPozAtamas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Notlar",
                table: "AltYukleniciPozAtamas",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalBirimFiyat",
                table: "AltYukleniciPozAtamas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalMiktar",
                table: "AltYukleniciPozAtamas",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtama_AtamaTarihi",
                table: "AltYukleniciPozAtamas",
                column: "AtamaTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtama_PozMetraj",
                table: "AltYukleniciPozAtamas",
                column: "PozMetrajId");

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtama_Sozlesme_PozMetraj",
                table: "AltYukleniciPozAtamas",
                columns: new[] { "AltYukleniciSozlesmeId", "PozMetrajId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AltYukleniciPozAtama_AtamaTarihi",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropIndex(
                name: "IX_AltYukleniciPozAtama_PozMetraj",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropIndex(
                name: "IX_AltYukleniciPozAtama_Sozlesme_PozMetraj",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropColumn(
                name: "AtamaTarihi",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropColumn(
                name: "KalanMiktar",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropColumn(
                name: "Notlar",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropColumn(
                name: "OriginalBirimFiyat",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropColumn(
                name: "OriginalMiktar",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtama_PozMetraj_Unique",
                table: "AltYukleniciPozAtamas",
                column: "PozMetrajId",
                unique: true);
        }
    }
}
