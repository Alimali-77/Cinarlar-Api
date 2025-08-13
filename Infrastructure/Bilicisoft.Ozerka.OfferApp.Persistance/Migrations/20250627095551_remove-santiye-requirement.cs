using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class removesantiyerequirement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "SirketId",
                table: "Projes",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldDefaultValue: 1L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "SirketId",
                table: "Projes",
                type: "bigint",
                nullable: false,
                defaultValue: 1L,
                oldClrType: typeof(long),
                oldType: "bigint");
        }
    }
}
