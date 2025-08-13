using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class addsirkettoproje : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "SantiyeId",
                table: "Projes",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AlterColumn<string>(
                name: "ProjeKod",
                table: "Projes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ProjeAdi",
                table: "Projes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "Projes",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "KisaAd",
                table: "Projes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<long>(
                name: "SirketId",
                table: "Projes",
                type: "bigint",
                nullable: false,
                defaultValue: 1L);

            migrationBuilder.CreateIndex(
                name: "IX_Projes_EnumProjeDurum",
                table: "Projes",
                column: "EnumProjeDurum");

            migrationBuilder.CreateIndex(
                name: "IX_Projes_ProjeKod",
                table: "Projes",
                column: "ProjeKod");

            migrationBuilder.CreateIndex(
                name: "IX_Projes_SirketId",
                table: "Projes",
                column: "SirketId");

            migrationBuilder.AddForeignKey(
                name: "FK_Projes_Sirkets_SirketId",
                table: "Projes",
                column: "SirketId",
                principalTable: "Sirkets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projes_Sirkets_SirketId",
                table: "Projes");

            migrationBuilder.DropIndex(
                name: "IX_Projes_EnumProjeDurum",
                table: "Projes");

            migrationBuilder.DropIndex(
                name: "IX_Projes_ProjeKod",
                table: "Projes");

            migrationBuilder.DropIndex(
                name: "IX_Projes_SirketId",
                table: "Projes");

            migrationBuilder.DropColumn(
                name: "SirketId",
                table: "Projes");

            migrationBuilder.AlterColumn<long>(
                name: "SantiyeId",
                table: "Projes",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProjeKod",
                table: "Projes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ProjeAdi",
                table: "Projes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "Projes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<string>(
                name: "KisaAd",
                table: "Projes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);
        }
    }
}
