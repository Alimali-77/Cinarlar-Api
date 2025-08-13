using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class ChangeEnumProjeDokuman : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EnumProjeDoktorTuru",
                table: "ProjeDokumans",
                newName: "EnumProjeDokumanTuru");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EnumProjeDokumanTuru",
                table: "ProjeDokumans",
                newName: "EnumProjeDoktorTuru");
        }
    }
}
