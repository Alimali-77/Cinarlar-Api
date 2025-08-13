using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class addsirkettomalzeme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "SirketId",
                table: "Malzemes",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Malzemes_SirketId",
                table: "Malzemes",
                column: "SirketId");

            migrationBuilder.AddForeignKey(
                name: "FK_Malzemes_Sirkets_SirketId",
                table: "Malzemes",
                column: "SirketId",
                principalTable: "Sirkets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Malzemes_Sirkets_SirketId",
                table: "Malzemes");

            migrationBuilder.DropIndex(
                name: "IX_Malzemes_SirketId",
                table: "Malzemes");

            migrationBuilder.DropColumn(
                name: "SirketId",
                table: "Malzemes");
        }
    }
}
