using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class fixprojeonay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Projes_ProjeKod",
                table: "Projes");

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "Projes",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<byte>(
                name: "EnumProjeDurum",
                table: "Projes",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<string>(
                name: "OnayAciklamasi",
                table: "ProjeOnays",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<byte>(
                name: "EnumProjeOnayDurumu",
                table: "ProjeOnays",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.CreateIndex(
                name: "IX_Projes_Durum",
                table: "Projes",
                column: "Durum");

            migrationBuilder.CreateIndex(
                name: "IX_Projes_KisaAd",
                table: "Projes",
                column: "KisaAd");

            migrationBuilder.CreateIndex(
                name: "IX_Projes_ProjeKod",
                table: "Projes",
                column: "ProjeKod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjeOnays_Durum",
                table: "ProjeOnays",
                column: "Durum");

            migrationBuilder.CreateIndex(
                name: "IX_ProjeOnays_EnumProjeOnayDurumu",
                table: "ProjeOnays",
                column: "EnumProjeOnayDurumu");

            migrationBuilder.CreateIndex(
                name: "IX_ProjeOnays_EnumProjeOnayTuru",
                table: "ProjeOnays",
                column: "EnumProjeOnayTuru");

            migrationBuilder.CreateIndex(
                name: "IX_ProjeOnays_OnayTarihi",
                table: "ProjeOnays",
                column: "OnayTarihi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Projes_Durum",
                table: "Projes");

            migrationBuilder.DropIndex(
                name: "IX_Projes_KisaAd",
                table: "Projes");

            migrationBuilder.DropIndex(
                name: "IX_Projes_ProjeKod",
                table: "Projes");

            migrationBuilder.DropIndex(
                name: "IX_ProjeOnays_Durum",
                table: "ProjeOnays");

            migrationBuilder.DropIndex(
                name: "IX_ProjeOnays_EnumProjeOnayDurumu",
                table: "ProjeOnays");

            migrationBuilder.DropIndex(
                name: "IX_ProjeOnays_EnumProjeOnayTuru",
                table: "ProjeOnays");

            migrationBuilder.DropIndex(
                name: "IX_ProjeOnays_OnayTarihi",
                table: "ProjeOnays");

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "Projes",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldDefaultValue: "");

            migrationBuilder.AlterColumn<byte>(
                name: "EnumProjeDurum",
                table: "Projes",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldDefaultValue: (byte)0);

            migrationBuilder.AlterColumn<string>(
                name: "OnayAciklamasi",
                table: "ProjeOnays",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000,
                oldDefaultValue: "");

            migrationBuilder.AlterColumn<byte>(
                name: "EnumProjeOnayDurumu",
                table: "ProjeOnays",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldDefaultValue: (byte)0);

            migrationBuilder.CreateIndex(
                name: "IX_Projes_ProjeKod",
                table: "Projes",
                column: "ProjeKod");
        }
    }
}
