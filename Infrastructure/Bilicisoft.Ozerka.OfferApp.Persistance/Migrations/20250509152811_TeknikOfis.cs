using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class TeknikOfis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Musteris",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumMusteriTur = table.Column<byte>(type: "tinyint", nullable: false),
                    IsTuzel = table.Column<bool>(type: "bit", nullable: false),
                    Unvan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KisaAd = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VergiTCNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VergiDairesi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WebAdres = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ulke = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Il = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ilce = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsEpostaGonderim = table.Column<bool>(type: "bit", nullable: false),
                    IsSmsGonderim = table.Column<bool>(type: "bit", nullable: false),
                    GSMSirketi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteris", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PozKitabis",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Yil = table.Column<int>(type: "int", nullable: false),
                    GecerlilikTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PozKitabis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MusteriYetkiliKisis",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MusteriId = table.Column<long>(type: "bigint", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Unvan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notlar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAktif = table.Column<bool>(type: "bit", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusteriYetkiliKisis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MusteriYetkiliKisis_Musteris_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteris",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Projes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjeKod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProjeAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SonTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnumProjeDurum = table.Column<byte>(type: "tinyint", nullable: false),
                    MusteriId = table.Column<long>(type: "bigint", nullable: false),
                    SantiyeId = table.Column<long>(type: "bigint", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projes_Musteris_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteris",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Projes_Santiyes_SantiyeId",
                        column: x => x.SantiyeId,
                        principalTable: "Santiyes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pozs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PozKitabiId = table.Column<long>(type: "bigint", nullable: false),
                    PozNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tanimi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnumBirim = table.Column<byte>(type: "tinyint", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    BirimFiyatTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsGrubu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AltIsGrubu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pozs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pozs_PozKitabis_PozKitabiId",
                        column: x => x.PozKitabiId,
                        principalTable: "PozKitabis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ihales",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjeId = table.Column<long>(type: "bigint", nullable: false),
                    IsinAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IhaleTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EKAPIKN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IhaleyiYapanIdare = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OngorulenYaklasikMaliyet = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    SozlesmeyeGoreIsinSuresi = table.Column<int>(type: "int", nullable: false),
                    OngorulenM2YaklasikMaliyeti = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    CalisilmayanDonemAraligi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToplamInsaatAlaniM2 = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    YillikOdenekDilimleri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsinNiteligi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAktif = table.Column<bool>(type: "bit", nullable: false),
                    EnumSozlesmeTuru = table.Column<byte>(type: "tinyint", nullable: false),
                    EnumFiyatFarki = table.Column<byte>(type: "tinyint", nullable: false),
                    EnumAvansDurumu = table.Column<byte>(type: "tinyint", nullable: false),
                    Notlar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ihales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ihales_Projes_ProjeId",
                        column: x => x.ProjeId,
                        principalTable: "Projes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjeDokumans",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjeId = table.Column<long>(type: "bigint", nullable: false),
                    DokumanId = table.Column<long>(type: "bigint", nullable: false),
                    EnumProjeDoktorTuru = table.Column<byte>(type: "tinyint", nullable: false),
                    KlasorYolu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjeDokumans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjeDokumans_Dokumans_DokumanId",
                        column: x => x.DokumanId,
                        principalTable: "Dokumans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjeDokumans_Projes_ProjeId",
                        column: x => x.ProjeId,
                        principalTable: "Projes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjeOnays",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjeId = table.Column<long>(type: "bigint", nullable: false),
                    OnaylayanId = table.Column<long>(type: "bigint", nullable: false),
                    EnumProjeOnayDurumu = table.Column<byte>(type: "tinyint", nullable: false),
                    OnayTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OnayAciklamasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnumProjeOnayTuru = table.Column<byte>(type: "tinyint", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjeOnays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjeOnays_Projes_ProjeId",
                        column: x => x.ProjeId,
                        principalTable: "Projes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjeOnays_Users_OnaylayanId",
                        column: x => x.OnaylayanId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjeYetkiliKisis",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjeId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    EnumProjeRolu = table.Column<byte>(type: "tinyint", nullable: false),
                    OzelNot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjeYetkiliKisis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjeYetkiliKisis_Projes_ProjeId",
                        column: x => x.ProjeId,
                        principalTable: "Projes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjeYetkiliKisis_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sozlesmes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjeId = table.Column<long>(type: "bigint", nullable: false),
                    SirketId = table.Column<long>(type: "bigint", nullable: false),
                    SozlesmeNumarasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SozlesmeKonusu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZeyilnameDahilToplamSozlesmeBedeli = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    SozlesmeTalepTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SozlesmeImzaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SozlesmeBaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SozlesmeBitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EnumSozlesmeTuru = table.Column<byte>(type: "tinyint", nullable: false),
                    EnumSozlesmeImzaDurumu = table.Column<byte>(type: "tinyint", nullable: false),
                    EnumOdemeSekli = table.Column<byte>(type: "tinyint", nullable: false),
                    SozlesmeBedeli = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    DamgaVergisi = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    KDVTevkifati = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    EnumAvansTeminatTuru = table.Column<byte>(type: "tinyint", nullable: false),
                    AvansTeminatTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EnumKesinTeminatTuru = table.Column<byte>(type: "tinyint", nullable: false),
                    KesinTeminatTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KesinTeminatTutari = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    IsAktif = table.Column<bool>(type: "bit", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sozlesmes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sozlesmes_Projes_ProjeId",
                        column: x => x.ProjeId,
                        principalTable: "Projes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sozlesmes_Sirkets_SirketId",
                        column: x => x.SirketId,
                        principalTable: "Sirkets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "YaklasikMaliyets",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjeId = table.Column<long>(type: "bigint", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToplamMaliyet = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    MuteahhitKarOrani = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    MuteahhitKarTutari = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    GenelToplam = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    IsAktif = table.Column<bool>(type: "bit", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YaklasikMaliyets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YaklasikMaliyets_Projes_ProjeId",
                        column: x => x.ProjeId,
                        principalTable: "Projes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IhaleDokumans",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IhaleId = table.Column<long>(type: "bigint", nullable: false),
                    DokumanId = table.Column<long>(type: "bigint", nullable: false),
                    EnumIhaleDokumanTuru = table.Column<byte>(type: "tinyint", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IhaleDokumans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IhaleDokumans_Dokumans_DokumanId",
                        column: x => x.DokumanId,
                        principalTable: "Dokumans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IhaleDokumans_Ihales_IhaleId",
                        column: x => x.IhaleId,
                        principalTable: "Ihales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AltYukleniciSozlesmes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SozlesmeId = table.Column<long>(type: "bigint", nullable: false),
                    TedarikciId = table.Column<long>(type: "bigint", nullable: false),
                    SozlesmeNumarasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SozlesmeImzaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SozlesmeBaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SozlesmeBitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EnumSozlesmeTuru = table.Column<byte>(type: "tinyint", nullable: false),
                    SozlesmeBedeli = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Notlar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAktif = table.Column<bool>(type: "bit", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AltYukleniciSozlesmes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AltYukleniciSozlesmes_Sozlesmes_SozlesmeId",
                        column: x => x.SozlesmeId,
                        principalTable: "Sozlesmes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AltYukleniciSozlesmes_Tedarikcis_TedarikciId",
                        column: x => x.TedarikciId,
                        principalTable: "Tedarikcis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SozlesmeDokumans",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SozlesmeId = table.Column<long>(type: "bigint", nullable: false),
                    DokumanId = table.Column<long>(type: "bigint", nullable: false),
                    EnumSozlesmeDokumanTuru = table.Column<byte>(type: "tinyint", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SozlesmeDokumans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SozlesmeDokumans_Dokumans_DokumanId",
                        column: x => x.DokumanId,
                        principalTable: "Dokumans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SozlesmeDokumans_Sozlesmes_SozlesmeId",
                        column: x => x.SozlesmeId,
                        principalTable: "Sozlesmes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DigerGiders",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YaklasikMaliyetId = table.Column<long>(type: "bigint", nullable: false),
                    EnumGiderTuru = table.Column<byte>(type: "tinyint", nullable: false),
                    GiderAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiderKodu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnumBirim = table.Column<byte>(type: "tinyint", nullable: false),
                    Adet = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Sure = table.Column<int>(type: "int", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DigerGiders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DigerGiders_YaklasikMaliyets_YaklasikMaliyetId",
                        column: x => x.YaklasikMaliyetId,
                        principalTable: "YaklasikMaliyets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PozMetrajs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YaklasikMaliyetId = table.Column<long>(type: "bigint", nullable: false),
                    PozId = table.Column<long>(type: "bigint", nullable: false),
                    PozNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImalatinCinsi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnumBirim = table.Column<byte>(type: "tinyint", nullable: false),
                    Miktar = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    IsElleGiris = table.Column<bool>(type: "bit", nullable: false),
                    SatinalmaIscilik = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    SatinalmaNakliye = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    SatinalmaMontaj = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    SatinalmaToplamFiyat = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    SecilenFiyat = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    MuteahhitKari = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    ToplamTutar = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Mahal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TalepId = table.Column<long>(type: "bigint", nullable: false),
                    IsSatinalmaGonderildi = table.Column<bool>(type: "bit", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PozMetrajs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PozMetrajs_Pozs_PozId",
                        column: x => x.PozId,
                        principalTable: "Pozs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PozMetrajs_Taleps_TalepId",
                        column: x => x.TalepId,
                        principalTable: "Taleps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PozMetrajs_YaklasikMaliyets_YaklasikMaliyetId",
                        column: x => x.YaklasikMaliyetId,
                        principalTable: "YaklasikMaliyets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AltYukleniciPozAtamas",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AltYukleniciSozlesmeId = table.Column<long>(type: "bigint", nullable: false),
                    PozMetrajId = table.Column<long>(type: "bigint", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Miktar = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    ToplamTutar = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    EklemeTarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkleyenId = table.Column<long>(type: "bigint", nullable: true),
                    GuncelleyenId = table.Column<long>(type: "bigint", nullable: true),
                    Durum = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AltYukleniciPozAtamas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AltYukleniciPozAtamas_AltYukleniciSozlesmes_AltYukleniciSozlesmeId",
                        column: x => x.AltYukleniciSozlesmeId,
                        principalTable: "AltYukleniciSozlesmes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AltYukleniciPozAtamas_PozMetrajs_PozMetrajId",
                        column: x => x.PozMetrajId,
                        principalTable: "PozMetrajs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtamas_AltYukleniciSozlesmeId",
                table: "AltYukleniciPozAtamas",
                column: "AltYukleniciSozlesmeId");

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciPozAtamas_PozMetrajId",
                table: "AltYukleniciPozAtamas",
                column: "PozMetrajId");

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciSozlesmes_SozlesmeId",
                table: "AltYukleniciSozlesmes",
                column: "SozlesmeId");

            migrationBuilder.CreateIndex(
                name: "IX_AltYukleniciSozlesmes_TedarikciId",
                table: "AltYukleniciSozlesmes",
                column: "TedarikciId");

            migrationBuilder.CreateIndex(
                name: "IX_DigerGiders_YaklasikMaliyetId",
                table: "DigerGiders",
                column: "YaklasikMaliyetId");

            migrationBuilder.CreateIndex(
                name: "IX_IhaleDokumans_DokumanId",
                table: "IhaleDokumans",
                column: "DokumanId");

            migrationBuilder.CreateIndex(
                name: "IX_IhaleDokumans_IhaleId",
                table: "IhaleDokumans",
                column: "IhaleId");

            migrationBuilder.CreateIndex(
                name: "IX_Ihales_ProjeId",
                table: "Ihales",
                column: "ProjeId");

            migrationBuilder.CreateIndex(
                name: "IX_MusteriYetkiliKisis_MusteriId",
                table: "MusteriYetkiliKisis",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetrajs_PozId",
                table: "PozMetrajs",
                column: "PozId");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetrajs_TalepId",
                table: "PozMetrajs",
                column: "TalepId");

            migrationBuilder.CreateIndex(
                name: "IX_PozMetrajs_YaklasikMaliyetId",
                table: "PozMetrajs",
                column: "YaklasikMaliyetId");

            migrationBuilder.CreateIndex(
                name: "IX_Pozs_PozKitabiId",
                table: "Pozs",
                column: "PozKitabiId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjeDokumans_DokumanId",
                table: "ProjeDokumans",
                column: "DokumanId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjeDokumans_ProjeId",
                table: "ProjeDokumans",
                column: "ProjeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjeOnays_OnaylayanId",
                table: "ProjeOnays",
                column: "OnaylayanId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjeOnays_ProjeId",
                table: "ProjeOnays",
                column: "ProjeId");

            migrationBuilder.CreateIndex(
                name: "IX_Projes_MusteriId",
                table: "Projes",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Projes_SantiyeId",
                table: "Projes",
                column: "SantiyeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjeYetkiliKisis_ProjeId",
                table: "ProjeYetkiliKisis",
                column: "ProjeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjeYetkiliKisis_UserId",
                table: "ProjeYetkiliKisis",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SozlesmeDokumans_DokumanId",
                table: "SozlesmeDokumans",
                column: "DokumanId");

            migrationBuilder.CreateIndex(
                name: "IX_SozlesmeDokumans_SozlesmeId",
                table: "SozlesmeDokumans",
                column: "SozlesmeId");

            migrationBuilder.CreateIndex(
                name: "IX_Sozlesmes_ProjeId",
                table: "Sozlesmes",
                column: "ProjeId");

            migrationBuilder.CreateIndex(
                name: "IX_Sozlesmes_SirketId",
                table: "Sozlesmes",
                column: "SirketId");

            migrationBuilder.CreateIndex(
                name: "IX_YaklasikMaliyets_ProjeId",
                table: "YaklasikMaliyets",
                column: "ProjeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AltYukleniciPozAtamas");

            migrationBuilder.DropTable(
                name: "DigerGiders");

            migrationBuilder.DropTable(
                name: "IhaleDokumans");

            migrationBuilder.DropTable(
                name: "MusteriYetkiliKisis");

            migrationBuilder.DropTable(
                name: "ProjeDokumans");

            migrationBuilder.DropTable(
                name: "ProjeOnays");

            migrationBuilder.DropTable(
                name: "ProjeYetkiliKisis");

            migrationBuilder.DropTable(
                name: "SozlesmeDokumans");

            migrationBuilder.DropTable(
                name: "AltYukleniciSozlesmes");

            migrationBuilder.DropTable(
                name: "PozMetrajs");

            migrationBuilder.DropTable(
                name: "Ihales");

            migrationBuilder.DropTable(
                name: "Sozlesmes");

            migrationBuilder.DropTable(
                name: "Pozs");

            migrationBuilder.DropTable(
                name: "YaklasikMaliyets");

            migrationBuilder.DropTable(
                name: "PozKitabis");

            migrationBuilder.DropTable(
                name: "Projes");

            migrationBuilder.DropTable(
                name: "Musteris");
        }
    }
}