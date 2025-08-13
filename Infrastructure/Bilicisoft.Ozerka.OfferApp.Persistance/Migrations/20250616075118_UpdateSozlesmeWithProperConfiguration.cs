using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSozlesmeWithProperConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AltYukleniciPozAtamas_AltYukleniciSozlesmes_AltYukleniciSozlesmeId",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropForeignKey(
                name: "FK_AltYukleniciSozlesmes_Sozlesmes_SozlesmeId",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropForeignKey(
                name: "FK_DepoSirkets_Sirkets_SirketId",
                table: "DepoSirkets");

            migrationBuilder.DropForeignKey(
                name: "FK_Malzemes_Sirkets_SirketId",
                table: "Malzemes");

            migrationBuilder.DropForeignKey(
                name: "FK_SantiyeSirkets_Sirkets_SirketId",
                table: "SantiyeSirkets");

            migrationBuilder.DropForeignKey(
                name: "FK_TalepTedarikcis_Tedarikcis_TedarikciId",
                table: "TalepTedarikcis");

            migrationBuilder.AlterColumn<string>(
                name: "VergiNumara",
                table: "Tedarikcis",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VergiDaire",
                table: "Tedarikcis",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Unvan",
                table: "Tedarikcis",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Tedarikcis",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "TedarikciGuid",
                table: "Tedarikcis",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "MerkezIl",
                table: "Tedarikcis",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Kod",
                table: "Tedarikcis",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Iban",
                table: "Tedarikcis",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Tedarikcis",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Adres",
                table: "Tedarikcis",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "Tedarikcis",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Tedarikcis",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SozlesmeNumarasi",
                table: "Sozlesmes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SozlesmeKonusu",
                table: "Sozlesmes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsAktif",
                table: "Sozlesmes",
                type: "bit",
                nullable: true,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<decimal>(
                name: "AvansKesintisiYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "AvansTeminatMektubuMiktari",
                table: "Sozlesmes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "AvansTeminatMektubuSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "AvansTutariYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<byte>(
                name: "EnumDovizTuru",
                table: "Sozlesmes",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<decimal>(
                name: "HakedisOdemeDovizKuru",
                table: "Sozlesmes",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 1m);

            migrationBuilder.AddColumn<decimal>(
                name: "IhzaratMiktariYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "IsinSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "IsverenTemsilcisi",
                table: "Sozlesmes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IsverenTemsilcisiTelefon",
                table: "Sozlesmes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "KesinKabulSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "KesinTeminatMektubuMiktari",
                table: "Sozlesmes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "KesinTeminatMektubuSuresiGun",
                table: "Sozlesmes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "NakitTeminatYuzde",
                table: "Sozlesmes",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Notlar",
                table: "Sozlesmes",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Stopaj",
                table: "Sozlesmes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "YerTeslimTarihi",
                table: "Sozlesmes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YukleniciDetayBilgileri",
                table: "Sozlesmes",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "VergiNo",
                table: "Sirkets",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "VergiDaire",
                table: "Sirkets",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Sirkets",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "MersisNo",
                table: "Sirkets",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "LogoUrl",
                table: "Sirkets",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Kod",
                table: "Sirkets",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "KisAd",
                table: "Sirkets",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Sirkets",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Adres",
                table: "Sirkets",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "Sirkets",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "SozlesmeNumarasi",
                table: "AltYukleniciSozlesmes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "AltYukleniciSozlesmes",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsAktif",
                table: "AltYukleniciSozlesmes",
                type: "bit",
                nullable: true,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.CreateIndex(
                name: "IX_Tedarikcis_Ad",
                table: "Tedarikcis",
                column: "Ad");

            migrationBuilder.CreateIndex(
                name: "IX_Tedarikcis_Email",
                table: "Tedarikcis",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Tedarikcis_Kod",
                table: "Tedarikcis",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tedarikcis_TedarikciGuid",
                table: "Tedarikcis",
                column: "TedarikciGuid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tedarikcis_Unvan",
                table: "Tedarikcis",
                column: "Unvan");

            migrationBuilder.CreateIndex(
                name: "IX_Tedarikcis_VergiNumara",
                table: "Tedarikcis",
                column: "VergiNumara");

            migrationBuilder.CreateIndex(
                name: "IX_Sozlesmes_SozlesmeNumarasi",
                table: "Sozlesmes",
                column: "SozlesmeNumarasi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sirkets_Ad",
                table: "Sirkets",
                column: "Ad");

            migrationBuilder.CreateIndex(
                name: "IX_Sirkets_Kod",
                table: "Sirkets",
                column: "Kod");

            migrationBuilder.CreateIndex(
                name: "IX_Sirkets_VergiNo",
                table: "Sirkets",
                column: "VergiNo");

            migrationBuilder.AddForeignKey(
                name: "FK_AltYukleniciPozAtamas_AltYukleniciSozlesmes_AltYukleniciSozlesmeId",
                table: "AltYukleniciPozAtamas",
                column: "AltYukleniciSozlesmeId",
                principalTable: "AltYukleniciSozlesmes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AltYukleniciSozlesmes_Sozlesmes_SozlesmeId",
                table: "AltYukleniciSozlesmes",
                column: "SozlesmeId",
                principalTable: "Sozlesmes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DepoSirkets_Sirkets_SirketId",
                table: "DepoSirkets",
                column: "SirketId",
                principalTable: "Sirkets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Malzemes_Sirkets_SirketId",
                table: "Malzemes",
                column: "SirketId",
                principalTable: "Sirkets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SantiyeSirkets_Sirkets_SirketId",
                table: "SantiyeSirkets",
                column: "SirketId",
                principalTable: "Sirkets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TalepTedarikcis_Tedarikcis_TedarikciId",
                table: "TalepTedarikcis",
                column: "TedarikciId",
                principalTable: "Tedarikcis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AltYukleniciPozAtamas_AltYukleniciSozlesmes_AltYukleniciSozlesmeId",
                table: "AltYukleniciPozAtamas");

            migrationBuilder.DropForeignKey(
                name: "FK_AltYukleniciSozlesmes_Sozlesmes_SozlesmeId",
                table: "AltYukleniciSozlesmes");

            migrationBuilder.DropForeignKey(
                name: "FK_DepoSirkets_Sirkets_SirketId",
                table: "DepoSirkets");

            migrationBuilder.DropForeignKey(
                name: "FK_Malzemes_Sirkets_SirketId",
                table: "Malzemes");

            migrationBuilder.DropForeignKey(
                name: "FK_SantiyeSirkets_Sirkets_SirketId",
                table: "SantiyeSirkets");

            migrationBuilder.DropForeignKey(
                name: "FK_TalepTedarikcis_Tedarikcis_TedarikciId",
                table: "TalepTedarikcis");

            migrationBuilder.DropIndex(
                name: "IX_Tedarikcis_Ad",
                table: "Tedarikcis");

            migrationBuilder.DropIndex(
                name: "IX_Tedarikcis_Email",
                table: "Tedarikcis");

            migrationBuilder.DropIndex(
                name: "IX_Tedarikcis_Kod",
                table: "Tedarikcis");

            migrationBuilder.DropIndex(
                name: "IX_Tedarikcis_TedarikciGuid",
                table: "Tedarikcis");

            migrationBuilder.DropIndex(
                name: "IX_Tedarikcis_Unvan",
                table: "Tedarikcis");

            migrationBuilder.DropIndex(
                name: "IX_Tedarikcis_VergiNumara",
                table: "Tedarikcis");

            migrationBuilder.DropIndex(
                name: "IX_Sozlesmes_SozlesmeNumarasi",
                table: "Sozlesmes");

            migrationBuilder.DropIndex(
                name: "IX_Sirkets_Ad",
                table: "Sirkets");

            migrationBuilder.DropIndex(
                name: "IX_Sirkets_Kod",
                table: "Sirkets");

            migrationBuilder.DropIndex(
                name: "IX_Sirkets_VergiNo",
                table: "Sirkets");

            migrationBuilder.DropColumn(
                name: "AvansKesintisiYuzde",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "AvansTeminatMektubuMiktari",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "AvansTeminatMektubuSuresiGun",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "AvansTutariYuzde",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "EnumDovizTuru",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "HakedisOdemeDovizKuru",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "IhzaratMiktariYuzde",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "IsinSuresiGun",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "IsverenTemsilcisi",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "IsverenTemsilcisiTelefon",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "KesinKabulSuresiGun",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "KesinTeminatMektubuMiktari",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "KesinTeminatMektubuSuresiGun",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "NakitTeminatYuzde",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "Notlar",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "Stopaj",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "YerTeslimTarihi",
                table: "Sozlesmes");

            migrationBuilder.DropColumn(
                name: "YukleniciDetayBilgileri",
                table: "Sozlesmes");

            migrationBuilder.AlterColumn<string>(
                name: "VergiNumara",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "VergiDaire",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Unvan",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "TedarikciGuid",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "MerkezIl",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Kod",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Iban",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Adres",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Tedarikcis",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SozlesmeNumarasi",
                table: "Sozlesmes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "SozlesmeKonusu",
                table: "Sozlesmes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<bool>(
                name: "IsAktif",
                table: "Sozlesmes",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true,
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "VergiNo",
                table: "Sirkets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "VergiDaire",
                table: "Sirkets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Telefon",
                table: "Sirkets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "MersisNo",
                table: "Sirkets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "LogoUrl",
                table: "Sirkets",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Kod",
                table: "Sirkets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "KisAd",
                table: "Sirkets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Sirkets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Adres",
                table: "Sirkets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "Sirkets",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "SozlesmeNumarasi",
                table: "AltYukleniciSozlesmes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Notlar",
                table: "AltYukleniciSozlesmes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<bool>(
                name: "IsAktif",
                table: "AltYukleniciSozlesmes",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true,
                oldDefaultValue: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AltYukleniciPozAtamas_AltYukleniciSozlesmes_AltYukleniciSozlesmeId",
                table: "AltYukleniciPozAtamas",
                column: "AltYukleniciSozlesmeId",
                principalTable: "AltYukleniciSozlesmes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AltYukleniciSozlesmes_Sozlesmes_SozlesmeId",
                table: "AltYukleniciSozlesmes",
                column: "SozlesmeId",
                principalTable: "Sozlesmes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DepoSirkets_Sirkets_SirketId",
                table: "DepoSirkets",
                column: "SirketId",
                principalTable: "Sirkets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Malzemes_Sirkets_SirketId",
                table: "Malzemes",
                column: "SirketId",
                principalTable: "Sirkets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SantiyeSirkets_Sirkets_SirketId",
                table: "SantiyeSirkets",
                column: "SirketId",
                principalTable: "Sirkets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TalepTedarikcis_Tedarikcis_TedarikciId",
                table: "TalepTedarikcis",
                column: "TedarikciId",
                principalTable: "Tedarikcis",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
