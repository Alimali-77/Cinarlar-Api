using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class ModifyPozMetrajRemoveToplam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ToplamTutar",
                table: "PozMetrajs",
                newName: "ToplamHamMaliyetWithKar");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ToplamHamMaliyetWithKar",
                table: "PozMetrajs",
                newName: "ToplamTutar");
        }
    }
}
