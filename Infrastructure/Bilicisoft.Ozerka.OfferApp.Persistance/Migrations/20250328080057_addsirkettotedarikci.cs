using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class addsirkettotedarikci : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
