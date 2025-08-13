// src\Core\Bilicisoft.Ozerka.OfferApp.Application\DTOs\ihales\IhaleDTO.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ihales
{
    public class IhaleCreateModel
    {
        public long ProjeId { get; set; }
        public string IsinAdi { get; set; }
        public string IhaleKayitNo { get; set; } = "";
        public DateTime IhaleTarihi { get; set; }
        public string IhaleyiYapanIdare { get; set; }
        public string IsinYeri { get; set; } = "";
        public EnumSozlesmeTuru EnumSozlesmeTuru { get; set; }
        public int SozlesmeyeGoreIsinSuresi { get; set; }
        public EnumDovizTuru EnumDovizTuru { get; set; } = EnumDovizTuru.TRY;
        public decimal Kur { get; set; } = 1.0M;
        public EnumAvansDurumu EnumAvansDurumu { get; set; }
        public decimal? AvanYuzdesi { get; set; } = null;
        public EnumFiyatFarki EnumFiyatFarki { get; set; }
        public decimal ItirazSikayetBedeli { get; set; } = 0;
        public string IsinNiteligi { get; set; } = "";
        public string CalisilmayanDonemAraligi { get; set; } = "";
        public decimal ToplamInsaatAlaniM2 { get; set; } = 0;
        public string YillikOdenekDilimleri { get; set; } = "";
        public EnumOrtakDurumu EnumOrtakDurumu { get; set; }
        public string BenzerIsGrubu { get; set; } = "";
        public decimal IsDeneyimOrani { get; set; } = 100.0M;

        public bool IsAktif { get; set; } = true;
        public string Notlar { get; set; } = "";
    }

    public class IhaleUpdateModel : IhaleCreateModel
    {
        public long Id { get; set; }
    }

    public class IhaleListVM
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public string ProjeAdi { get; set; }
        public string IsinAdi { get; set; }
        public string IhaleKayitNo { get; set; }
        public DateTime IhaleTarihi { get; set; }
        public string IhaleyiYapanIdare { get; set; }
        public string IsinYeri { get; set; }
        public EnumSozlesmeTuru EnumSozlesmeTuru { get; set; }
        public string EnumSozlesmeTuruAd { get; set; }
        public int SozlesmeyeGoreIsinSuresi { get; set; }
        public EnumDovizTuru EnumDovizTuru { get; set; }
        public string EnumDovizTuruAd { get; set; }
        public decimal Kur { get; set; }
        public EnumAvansDurumu EnumAvansDurumu { get; set; }
        public string EnumAvansDurumuAd { get; set; }
        public decimal? AvanYuzdesi { get; set; }
        public EnumFiyatFarki EnumFiyatFarki { get; set; }
        public string EnumFiyatFarkiAd { get; set; }
        public decimal ItirazSikayetBedeli { get; set; }
        public EnumOrtakDurumu EnumOrtakDurumu { get; set; }
        public string EnumOrtakDurumuAd { get; set; }
        public string BenzerIsGrubu { get; set; }
        public decimal IsDeneyimOrani { get; set; }
        public bool IsAktif { get; set; }
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }

    public class IhaleDetailVM : IhaleListVM
    {
        public string IsinNiteligi { get; set; }
        public string CalisilmayanDonemAraligi { get; set; }
        public decimal ToplamInsaatAlaniM2 { get; set; }
        public string YillikOdenekDilimleri { get; set; }
        public string Notlar { get; set; }
        public List<IhaleDokumanVM> Dokumanlar { get; set; }
    }

    public class IhaleDokumanVM
    {
        public long Id { get; set; }
        public long IhaleId { get; set; }
        public long DokumanId { get; set; }
        public string DokumanAdi { get; set; }
        public string DokumanYolu { get; set; }
        public EnumIhaleDokumanTuru EnumIhaleDokumanTuru { get; set; }
        public string EnumIhaleDokumanTuruAd { get; set; }
        public DateTime EklemeTarih { get; set; }
    }

    public class IhaleDokumanCreateModel
    {
        public long IhaleId { get; set; }
        public IFormFile File { get; set; }
        public EnumIhaleDokumanTuru EnumIhaleDokumanTuru { get; set; }
    }

    public class YillikOdenekDilimi
    {
        public int Yil { get; set; }
        public decimal Oran { get; set; }
    }

    public class DovizKurValidationRequest
    {
        public EnumDovizTuru EnumDovizTuru { get; set; }
        public decimal Kur { get; set; }
    }
}