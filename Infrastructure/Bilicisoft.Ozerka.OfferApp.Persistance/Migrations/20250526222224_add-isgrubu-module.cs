using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class addisgrubumodule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PozMetrajs_YaklasikMaliyetId",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_AltYukleniciPozAtamas_AltYukleniciSozlesmeId",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropIndex(
                name: "IX_AltYukleniciPozAtamas_PozMetrajId",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropColumn(
                name: "AltIsGrubu",
                table: "Pozs");

            migrationBuilder.DropColumn(
                name: "IsGrubu",
                table: "Pozs");

            migrationBuilder.RenameIndex(
                name: "IX_YaklasikMaliyets_ProjeId",
                table: "YaklasikMaliyets",
                newName: "IX_YaklasikMaliyet_Proje");

            migrationBuilder.AddColumn<long>(
                name: "IsGrubuId",
                table: "Pozs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "IsGrubuId",
                table: "PozMetrajs",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "IsGrubuId",
                table: "AltYukleniciPozAtamas",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "IsGrublari",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjeId = table.Column<long>(type: "bigint", nullable: false),
                    ParentId = table.Column<long>(type: "bigint", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Kod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Seviye = table.Column<int>(type: "int", nullable: false),
                    Sira = table.Column<int>(type: "int", nullable: false),
                    FullPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    HasChildren = table.Column<bool>(type: "bit", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IsGrublari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IsGrublari_IsGrublari_ParentId",
                        column: x => x.ParentId,
                        principalTable: "IsGrublari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IsGrublari_Projes_ProjeId",
                        column: x => x.ProjeId,
                        principalTable: "Projes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Poz_IsGrubu",
                table: "Pozs",
                column: "IsGrubuId");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_IsGrubu",
                table: "PozMetrajs",
                column: "IsGrubuId");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_YaklasikMaliyet_IsGrubu",
                table: "PozMetrajs",
                columns: new[] { "YaklasikMaliyetId", "IsGrubuId" });

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtama_IsGrubu",
                table: "AltYukleniciPozAtamas",
                column: "IsGrubuId");

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtama_PozMetraj_Unique",
                table: "AltYukleniciPozAtamas",
                column: "PozMetrajId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtama_Sozlesme_IsGrubu",
                table: "AltYukleniciPozAtamas",
                columns: new[] { "AltYukleniciSozlesmeId", "IsGrubuId" });

            migrationBuilder.CreateIndex(
                name: "IX_IsGrublari_ParentId",
                table: "IsGrublari",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_IsGrubu_FullPath",
                table: "IsGrublari",
                column: "FullPath");

            migrationBuilder.CreateIndex(
                name: "IX_IsGrubu_Proje_Kod",
                table: "IsGrublari",
                columns: new[] { "ProjeId", "Kod" });

            migrationBuilder.CreateIndex(
                name: "IX_IsGrubu_Proje_Parent",
                table: "IsGrublari",
                columns: new[] { "ProjeId", "ParentId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AltYukleniciPozAtamas_IsGrublari_IsGrubuId",
                table: "AltYukleniciPozAtamas",
                column: "IsGrubuId",
                principalTable: "IsGrublari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PozMetrajs_IsGrublari_IsGrubuId",
                table: "PozMetrajs",
                column: "IsGrubuId",
                principalTable: "IsGrublari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pozs_IsGrublari_IsGrubuId",
                table: "Pozs",
                column: "IsGrubuId",
                principalTable: "IsGrublari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AltYukleniciPozAtamas_IsGrublari_IsGrubuId",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropForeignKey(
                name: "FK_PozMetrajs_IsGrublari_IsGrubuId",
                table: "PozMetrajs");

            migrationBuilder.DropForeignKey(
                name: "FK_Pozs_IsGrublari_IsGrubuId",
                table: "Pozs");

            migrationBuilder.DropTable(
                name: "IsGrublari");

            migrationBuilder.DropIndex(
                name: "IX_Poz_IsGrubu",
                table: "Pozs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_IsGrubu",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_YaklasikMaliyet_IsGrubu",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_AltYukleniciPozAtama_IsGrubu",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropIndex(
                name: "IX_AltYukleniciPozAtama_PozMetraj_Unique",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropIndex(
                name: "IX_AltYukleniciPozAtama_Sozlesme_IsGrubu",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropColumn(
                name: "IsGrubuId",
                table: "Pozs");

            migrationBuilder.DropColumn(
                name: "IsGrubuId",
                table: "PozMetrajs");

            migrationBuilder.DropColumn(
                name: "IsGrubuId",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.RenameIndex(
                name: "IX_YaklasikMaliyet_Proje",
                table: "YaklasikMaliyets",
                newName: "IX_YaklasikMaliyets_ProjeId");

            migrationBuilder.AddColumn<string>(
                name: "AltIsGrubu",
                table: "Pozs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IsGrubu",
                table: "Pozs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetrajs_YaklasikMaliyetId",
                table: "PozMetrajs",
                column: "YaklasikMaliyetId");

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtamas_AltYukleniciSozlesmeId",
                table: "AltYukleniciPozAtamas",
                column: "AltYukleniciSozlesmeId");

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtamas_PozMetrajId",
                table: "AltYukleniciPozAtamas",
                column: "PozMetrajId");
        }
    }
}
