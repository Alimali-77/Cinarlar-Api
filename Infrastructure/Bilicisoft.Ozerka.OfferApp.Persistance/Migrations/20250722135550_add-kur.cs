using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class addkur : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "EnumDovizTuru",
                table: "Ihales",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateIndex(
                name: "IX_Ihales_EnumDovizTuru",
                table: "Ihales",
                column: "EnumDovizTuru");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ihales_EnumDovizTuru",
                table: "Ihales");

            migrationBuilder.DropColumn(
                name: "EnumDovizTuru",
                table: "Ihales");
        }
    }
}
