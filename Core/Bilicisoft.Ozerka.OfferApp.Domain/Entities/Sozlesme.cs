// File: Bilicisoft.Ozerka.OfferApp.Domain/Entities/Sozlesme.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Sozlesme : BaseEntity
    {
        // Existing fields
        public long ProjeId { get; set; }
        public long? SirketId { get; set; } // YÜKLENİCİ - REQUIRED FOR CONTRACTOR INFO
        public string SozlesmeNumarasi { get; set; } = ""; // SÖZLEŞME NO
        public string SozlesmeKonusu { get; set; } = ""; // SÖZLEŞMENİN KONUSU
        public decimal ZeyilnameDahilToplamSozlesmeBedeli { get; set; }
        public DateTime SozlesmeTalepTarihi { get; set; }
        public DateTime SozlesmeImzaTarihi { get; set; } // SÖZLEŞME İMZA TARİHİ
        public DateTime SozlesmeBaslangicTarihi { get; set; }
        public DateTime SozlesmeBitisTarihi { get; set; } // İŞİN BİTİŞ TARİHİ
        public EnumSozlesmeTuru EnumSozlesmeTuru { get; set; } // SÖZLEŞMENİN CİNSİ
        public EnumSozlesmeImzaDurumu EnumSozlesmeImzaDurumu { get; set; }
        public EnumOdemeSekli EnumOdemeSekli { get; set; } // UPDATED TO USE PROPER ENUM
        public decimal SozlesmeBedeli { get; set; } // SÖZLEŞME BEDELİ
        
        // UPDATED: Changed to percentage-based calculations
        public decimal DamgaVergisiYuzde { get; set; } // DAMGA VERGİSİ (%)
        public decimal KDVTevkifatiYuzde { get; set; } // KDV TEVKİFATI (%)
        public decimal StopajYuzde { get; set; } // STOPAJ (%)
        
        public EnumTeminatTuru EnumAvansTeminatTuru { get; set; }
        public DateTime? AvansTeminatTarihi { get; set; }
        public EnumTeminatTuru EnumKesinTeminatTuru { get; set; }
        public DateTime? KesinTeminatTarihi { get; set; }
        public decimal KesinTeminatTutari { get; set; }
        public bool? IsAktif { get; set; } // Changed to nullable bool

        // CONTRACT DETAIL FIELDS
        public string IsverenTemsilcisi { get; set; } = ""; // İŞVEREN TEMSİLCİSİ
        public string IsverenTemsilcisiTelefon { get; set; } = ""; // İRTİBAT TELEFONU
        public DateTime? YerTeslimTarihi { get; set; } // YER TESLİM TARİHİ
        public int IsinSuresiGun { get; set; } // İŞİN SÜRESİ (in days)
        public decimal HakedisOdemeDovizKuru { get; set; } = 1; // HAKEDİŞ ÖDEMELERİNE ESAS ALINACAK DÖVİZ KURU
        public decimal AvansTutariYuzde { get; set; } // AVANS TUTARI (%)
        public decimal AvansKesintisiYuzde { get; set; } // AVANS KESİNTİSİ (%)
        public decimal IhzaratMiktariYuzde { get; set; } // İHZARAT MİKTARI (%)
        public decimal AvansTeminatMektubuMiktari { get; set; } // AVANS TEMİNAT MEKTUBU MİKTARI
        public int AvansTeminatMektubuSuresiGun { get; set; } // AVANS TEMİNAT MEKTUBU SÜRESİ
        public decimal KesinTeminatMektubuMiktari { get; set; } // KESİN TEMİNAT MEKTUBU MİKTARI
        public int KesinTeminatMektubuSuresiGun { get; set; } // KESİN TEMİNAT MEKTUBU SÜRESİ
        public decimal NakitTeminatYuzde { get; set; } // NAKİT TEMİNAT (%)
        public int KesinKabulSuresiGun { get; set; } // KESİN KABUL SÜRESİ
        public EnumDovizTuru EnumDovizTuru { get; set; } = EnumDovizTuru.TRY; // Currency type
        public string Notlar { get; set; } = ""; // Additional notes

        // Navigation properties
        public Proje Proje { get; set; }
        public Sirket Sirket { get; set; } // CONTRACTOR INFORMATION VIA SIRKET
        public ICollection<SozlesmeDokuman> SozlesmeDokumans { get; set; }
        public ICollection<AltYukleniciSozlesme> AltYukleniciSozlesmes { get; set; }

        // Helper property to get the actual active status
        public bool IsActive => IsAktif ?? true;

        // UPDATED: Calculated properties with percentage-based taxes
        public decimal DamgaVergisiTutari => SozlesmeBedeli * DamgaVergisiYuzde / 100;
        public decimal KDVTevkifatiTutari => SozlesmeBedeli * KDVTevkifatiYuzde / 100;
        public decimal StopajTutari => SozlesmeBedeli * StopajYuzde / 100;
        public decimal AvansTutari => SozlesmeBedeli * AvansTutariYuzde / 100;
        public decimal AvansKesintisi => SozlesmeBedeli * AvansKesintisiYuzde / 100;
        public decimal IhzaratMiktari => SozlesmeBedeli * IhzaratMiktariYuzde / 100;
        public decimal NakitTeminatMiktari => SozlesmeBedeli * NakitTeminatYuzde / 100;
        public decimal ToplamKesintiler => AvansKesintisi + IhzaratMiktari + DamgaVergisiTutari + StopajTutari + KDVTevkifatiTutari;
        public decimal NetOdenecekTutar => SozlesmeBedeli - ToplamKesintiler;

        // Date calculations
        public DateTime? AvansTeminatBitisTarihi => AvansTeminatTarihi?.AddDays(AvansTeminatMektubuSuresiGun);
        public DateTime? KesinTeminatBitisTarihi => KesinTeminatTarihi?.AddDays(KesinTeminatMektubuSuresiGun);
        public DateTime? KesinKabulBitisTarihi => SozlesmeBitisTarihi.AddDays(KesinKabulSuresiGun);

        // Status calculations
        public int KalanGunSayisi => (SozlesmeBitisTarihi - DateTime.Now).Days;
        public bool SuresiYakinlasiyorMu => DateTime.Now.AddDays(30) >= SozlesmeBitisTarihi;

        // Contractor information from Sirket
        public string YukleniciUnvan => Sirket?.Ad ?? "";
        public string YukleniciAdres => Sirket?.Adres ?? "";
        public string YukleniciTelefon => Sirket?.Telefon ?? "";
        public string YukleniciEmail => Sirket?.Email ?? "";
        public string YukleniciVergiNo => Sirket?.VergiNo ?? "";
        public string YukleniciVergiDaire => Sirket?.VergiDaire ?? "";
        public string YukleniciMersisNo => Sirket?.MersisNo ?? "";
    }
}