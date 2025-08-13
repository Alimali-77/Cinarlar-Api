using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddIlIlce : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WebAdres",
                table: "Musteris",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "VergiTCNo",
                table: "Musteris",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "VergiDairesi",
                table: "Musteris",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Unvan",
                table: "Musteris",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Ulke",
                table: "Musteris",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Türkiye",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Musteris",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "KisaAd",
                table: "Musteris",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsSmsGonderim",
                table: "Musteris",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsEpostaGonderim",
                table: "Musteris",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Ilce",
                table: "Musteris",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Il",
                table: "Musteris",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "GSMSirketi",
                table: "Musteris",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "EnumMusteriTur",
                table: "Musteris",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Musteris",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Adres",
                table: "Musteris",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<long>(
                name: "IlId",
                table: "Musteris",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "IlceId",
                table: "Musteris",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Ils",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SehirName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ils", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ilces",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IlceName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    SehirId = table.Column<long>(type: "bigint", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ilces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ilces_Ils_SehirId",
                        column: x => x.SehirId,
                        principalTable: "Ils",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Musteris_Email",
                table: "Musteris",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Musteris_IlceId",
                table: "Musteris",
                column: "IlceId");

            migrationBuilder.CreateIndex(
                name: "IX_Musteris_IlId",
                table: "Musteris",
                column: "IlId");

            migrationBuilder.CreateIndex(
                name: "IX_Musteris_VergiTCNo",
                table: "Musteris",
                column: "VergiTCNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ilces_SehirId",
                table: "Ilces",
                column: "SehirId");

            migrationBuilder.CreateIndex(
                name: "IX_Ilces_SehirId_IlceName",
                table: "Ilces",
                columns: new[] { "SehirId", "IlceName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ils_SehirName",
                table: "Ils",
                column: "SehirName",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Musteris_Ilces_IlceId",
                table: "Musteris",
                column: "IlceId",
                principalTable: "Ilces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Musteris_Ils_IlId",
                table: "Musteris",
                column: "IlId",
                principalTable: "Ils",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Musteris_Ilces_IlceId",
                table: "Musteris");

            migrationBuilder.DropForeignKey(
                name: "FK_Musteris_Ils_IlId",
                table: "Musteris");

            migrationBuilder.DropTable(
                name: "Ilces");

            migrationBuilder.DropTable(
                name: "Ils");

            migrationBuilder.DropIndex(
                name: "IX_Musteris_Email",
                table: "Musteris");

            migrationBuilder.DropIndex(
                name: "IX_Musteris_IlceId",
                table: "Musteris");

            migrationBuilder.DropIndex(
                name: "IX_Musteris_IlId",
                table: "Musteris");

            migrationBuilder.DropIndex(
                name: "IX_Musteris_VergiTCNo",
                table: "Musteris");

            migrationBuilder.DropColumn(
                name: "IlId",
                table: "Musteris");

            migrationBuilder.DropColumn(
                name: "IlceId",
                table: "Musteris");

            migrationBuilder.AlterColumn<string>(
                name: "WebAdres",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "VergiTCNo",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "VergiDairesi",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Unvan",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Ulke",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Türkiye");

            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "KisaAd",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<bool>(
                name: "IsSmsGonderim",
                table: "Musteris",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsEpostaGonderim",
                table: "Musteris",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Ilce",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Il",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "GSMSirketi",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<byte>(
                name: "EnumMusteriTur",
                table: "Musteris",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Adres",
                table: "Musteris",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);
        }
    }
}
