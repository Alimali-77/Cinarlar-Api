using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class addsirkettedarikci : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tedarikcis_Sirkets_SirketId",
                table: "Tedarikcis");

            migrationBuilder.DropIndex(
                name: "IX_Tedarikcis_SirketId",
                table: "Tedarikcis");

            migrationBuilder.DropColumn(
                name: "SirketId",
                table: "Tedarikcis");

            migrationBuilder.CreateTable(
                name: "SirketTedarikcis",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SirketId = table.Column<long>(type: "bigint", nullable: false),
                    TedarikciId = table.Column<long>(type: "bigint", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SirketTedarikcis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SirketTedarikcis_Sirkets_SirketId",
                        column: x => x.SirketId,
                        principalTable: "Sirkets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SirketTedarikcis_Tedarikcis_TedarikciId",
                        column: x => x.TedarikciId,
                        principalTable: "Tedarikcis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SirketTedarikcis_SirketId",
                table: "SirketTedarikcis",
                column: "SirketId");

            migrationBuilder.CreateIndex(
                name: "IX_SirketTedarikcis_TedarikciId",
                table: "SirketTedarikcis",
                column: "TedarikciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SirketTedarikcis");

            migrationBuilder.AddColumn<long>(
                name: "SirketId",
                table: "Tedarikcis",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tedarikcis_SirketId",
                table: "Tedarikcis",
                column: "SirketId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tedarikcis_Sirkets_SirketId",
                table: "Tedarikcis",
                column: "SirketId",
                principalTable: "Sirkets",
                principalColumn: "Id");
        }
    }
}
