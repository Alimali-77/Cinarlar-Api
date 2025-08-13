using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class addpozmetrajhesaplama : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_PozMetrajs_TalepId",
                table: "PozMetrajs",
                newName: "IX_PozMetraj_TalepId");

            migrationBuilder.RenameIndex(
                name: "IX_PozMetrajs_PozId",
                table: "PozMetrajs",
                newName: "IX_PozMetraj_PozId");

            migrationBuilder.RenameIndex(
                name: "IX_PozMetraj_IsGrubu",
                table: "PozMetrajs",
                newName: "IX_PozMetraj_IsGrubuId");

            migrationBuilder.AlterColumn<string>(
                name: "PozNo",
                table: "PozMetrajs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Mahal",
                table: "PozMetrajs",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsSatinalmaGonderildi",
                table: "PozMetrajs",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsElleGiris",
                table: "PozMetrajs",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "ImalatinCinsi",
                table: "PozMetrajs",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "PozMetrajHesaplamalari",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PozMetrajId = table.Column<long>(type: "bigint", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Adet = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Boy = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    En = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Yukseklik = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    Azi = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    IsMinha = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Sira = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PozMetrajHesaplamalari", x => x.Id);
                    table.CheckConstraint("CK_PozMetrajHesaplama_Adet_Positive", "[Adet] > 0");
                    table.CheckConstraint("CK_PozMetrajHesaplama_Boy_Positive", "[Boy] > 0");
                    table.CheckConstraint("CK_PozMetrajHesaplama_En_Positive", "[En] > 0");
                    table.CheckConstraint("CK_PozMetrajHesaplama_Sira_Positive", "[Sira] > 0");
                    table.CheckConstraint("CK_PozMetrajHesaplama_Yukseklik_Positive", "[Yukseklik] > 0");
                    table.ForeignKey(
                        name: "FK_PozMetrajHesaplamalari_PozMetrajs_PozMetrajId",
                        column: x => x.PozMetrajId,
                        principalTable: "PozMetrajs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_IsGrubu_Durum",
                table: "PozMetrajs",
                columns: new[] { "IsGrubuId", "Durum" });

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_IsSatinalmaGonderildi",
                table: "PozMetrajs",
                column: "IsSatinalmaGonderildi");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_PozNo",
                table: "PozMetrajs",
                column: "PozNo");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_YaklasikMaliyet_Durum",
                table: "PozMetrajs",
                columns: new[] { "YaklasikMaliyetId", "Durum" });

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_YaklasikMaliyetId",
                table: "PozMetrajs",
                column: "YaklasikMaliyetId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PozMetraj_BirimFiyat_NonNegative",
                table: "PozMetrajs",
                sql: "[BirimFiyat] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PozMetraj_Miktar_Positive",
                table: "PozMetrajs",
                sql: "[Miktar] > 0");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetrajHesaplama_PozMetrajId",
                table: "PozMetrajHesaplamalari",
                column: "PozMetrajId");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetrajHesaplama_PozMetrajId_Durum",
                table: "PozMetrajHesaplamalari",
                columns: new[] { "PozMetrajId", "Durum" });

            migrationBuilder.CreateIndex(
                name: "IX_PozMetrajHesaplama_PozMetrajId_Sira",
                table: "PozMetrajHesaplamalari",
                columns: new[] { "PozMetrajId", "Sira" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PozMetrajHesaplamalari");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_IsGrubu_Durum",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_IsSatinalmaGonderildi",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_PozNo",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_YaklasikMaliyet_Durum",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_YaklasikMaliyetId",
                table: "PozMetrajs");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PozMetraj_BirimFiyat_NonNegative",
                table: "PozMetrajs");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PozMetraj_Miktar_Positive",
                table: "PozMetrajs");

            migrationBuilder.RenameIndex(
                name: "IX_PozMetraj_TalepId",
                table: "PozMetrajs",
                newName: "IX_PozMetrajs_TalepId");

            migrationBuilder.RenameIndex(
                name: "IX_PozMetraj_PozId",
                table: "PozMetrajs",
                newName: "IX_PozMetrajs_PozId");

            migrationBuilder.RenameIndex(
                name: "IX_PozMetraj_IsGrubuId",
                table: "PozMetrajs",
                newName: "IX_PozMetraj_IsGrubu");

            migrationBuilder.AlterColumn<string>(
                name: "PozNo",
                table: "PozMetrajs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Mahal",
                table: "PozMetrajs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<bool>(
                name: "IsSatinalmaGonderildi",
                table: "PozMetrajs",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsElleGiris",
                table: "PozMetrajs",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "ImalatinCinsi",
                table: "PozMetrajs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
