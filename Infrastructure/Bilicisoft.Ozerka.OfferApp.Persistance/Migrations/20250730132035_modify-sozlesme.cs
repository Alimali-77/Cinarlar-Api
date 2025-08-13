using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class modifysozlesme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DamgaVergisi",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "KDVTevkifati",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "Stopaj",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "YukleniciDetayBilgileri",
                table: "Sozlesmes");

            migrationBuilder.AlterColumn<decimal>(
                name: "NakitTeminatYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AlterColumn<int>(
                name: "KesinTeminatMektubuSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "KesinTeminatMektubuMiktari",
                table: "Sozlesmes",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "KesinKabulSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "IsinSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "IhzaratMiktariYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "HakedisOdemeDovizKuru",
                table: "Sozlesmes",
                type: "decimal(10,4)",
                precision: 10,
                scale: 4,
                nullable: false,
                defaultValue: 1m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldDefaultValue: 1m);

            migrationBuilder.AlterColumn<byte>(
                name: "EnumDovizTuru",
                table: "Sozlesmes",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<decimal>(
                name: "AvansTutariYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AlterColumn<int>(
                name: "AvansTeminatMektubuSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "AvansTeminatMektubuMiktari",
                table: "Sozlesmes",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "AvansKesintisiYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "DamgaVergisiYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "KDVTevkifatiYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "StopajYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_Sozlesmes_SozlesmeBitisTarihi",
                table: "Sozlesmes",
                column: "SozlesmeBitisTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_Sozlesmes_SozlesmeImzaTarihi",
                table: "Sozlesmes",
                column: "SozlesmeImzaTarihi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sozlesmes_SozlesmeBitisTarihi",
                table: "Sozlesmes");

            migrationBuilder.DropIndex(
                name: "IX_Sozlesmes_SozlesmeImzaTarihi",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "DamgaVergisiYuzde",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "KDVTevkifatiYuzde",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "StopajYuzde",
                table: "Sozlesmes");

            migrationBuilder.AlterColumn<decimal>(
                name: "NakitTeminatYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "KesinTeminatMektubuSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "KesinTeminatMektubuMiktari",
                table: "Sozlesmes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4,
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "KesinKabulSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "IsinSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1);

            migrationBuilder.AlterColumn<decimal>(
                name: "IhzaratMiktariYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "HakedisOdemeDovizKuru",
                table: "Sozlesmes",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 1m,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,4)",
                oldPrecision: 10,
                oldScale: 4,
                oldDefaultValue: 1m);

            migrationBuilder.AlterColumn<byte>(
                name: "EnumDovizTuru",
                table: "Sozlesmes",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldDefaultValue: (byte)0);

            migrationBuilder.AlterColumn<decimal>(
                name: "AvansTutariYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "AvansTeminatMektubuSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "AvansTeminatMektubuMiktari",
                table: "Sozlesmes",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4,
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "AvansKesintisiYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldDefaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DamgaVergisi",
                table: "Sozlesmes",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "KDVTevkifati",
                table: "Sozlesmes",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Stopaj",
                table: "Sozlesmes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "YukleniciDetayBilgileri",
                table: "Sozlesmes",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");
        }
    }
}
