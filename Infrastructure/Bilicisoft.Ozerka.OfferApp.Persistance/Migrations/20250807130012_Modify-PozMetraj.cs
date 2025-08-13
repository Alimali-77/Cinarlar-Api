using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class ModifyPozMetraj : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_YaklasikMaliyet_Durum",
                table: "PozMetrajs");

            migrationBuilder.AlterColumn<long>(
                name: "YaklasikMaliyetId",
                table: "PozMetrajs",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<long>(
                name: "AltYukleniciSozlesmeId",
                table: "PozMetrajs",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EnumPozMetrajTuru",
                table: "PozMetrajs",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_AltYukleniciSozlesme_IsGrubu",
                table: "PozMetrajs",
                columns: new[] { "AltYukleniciSozlesmeId", "IsGrubuId" });

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_AltYukleniciSozlesmeId",
                table: "PozMetrajs",
                column: "AltYukleniciSozlesmeId");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_EnumPozMetrajTuru",
                table: "PozMetrajs",
                column: "EnumPozMetrajTuru");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_Type_AltYukleniciSozlesme_Durum",
                table: "PozMetrajs",
                columns: new[] { "EnumPozMetrajTuru", "AltYukleniciSozlesmeId", "Durum" });

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_Type_YaklasikMaliyet_Durum",
                table: "PozMetrajs",
                columns: new[] { "EnumPozMetrajTuru", "YaklasikMaliyetId", "Durum" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_PozMetraj_ParentId_Logic",
                table: "PozMetrajs",
                sql: "([EnumPozMetrajTuru] = 1 AND [YaklasikMaliyetId] IS NOT NULL AND [AltYukleniciSozlesmeId] IS NULL) OR ([EnumPozMetrajTuru] = 2 AND [AltYukleniciSozlesmeId] IS NOT NULL AND [YaklasikMaliyetId] IS NULL)");

            migrationBuilder.AddForeignKey(
                name: "FK_PozMetrajs_AltYukleniciSozlesmes_AltYukleniciSozlesmeId",
                table: "PozMetrajs",
                column: "AltYukleniciSozlesmeId",
                principalTable: "AltYukleniciSozlesmes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PozMetrajs_AltYukleniciSozlesmes_AltYukleniciSozlesmeId",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_AltYukleniciSozlesme_IsGrubu",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_AltYukleniciSozlesmeId",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_EnumPozMetrajTuru",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_Type_AltYukleniciSozlesme_Durum",
                table: "PozMetrajs");

            migrationBuilder.DropIndex(
                name: "IX_PozMetraj_Type_YaklasikMaliyet_Durum",
                table: "PozMetrajs");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PozMetraj_ParentId_Logic",
                table: "PozMetrajs");

            migrationBuilder.DropColumn(
                name: "AltYukleniciSozlesmeId",
                table: "PozMetrajs");

            migrationBuilder.DropColumn(
                name: "EnumPozMetrajTuru",
                table: "PozMetrajs");

            migrationBuilder.AlterColumn<long>(
                name: "YaklasikMaliyetId",
                table: "PozMetrajs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PozMetraj_YaklasikMaliyet_Durum",
                table: "PozMetrajs",
                columns: new[] { "YaklasikMaliyetId", "Durum" });
        }
    }
}
