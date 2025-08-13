// src\Core\Bilicisoft.Ozerka.OfferApp.Domain\Entities\AltYukleniciSozlesme.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class AltYukleniciSozlesme : BaseEntity
    {
        // EXISTING FIELDS
        public long SozlesmeId { get; set; }
        public long TedarikciId { get; set; } // Link to existing Tedarikci entity
        public string SozlesmeNumarasi { get; set; }
        public DateTime SozlesmeImzaTarihi { get; set; }
        public DateTime SozlesmeBaslangicTarihi { get; set; }
        public DateTime SozlesmeBitisTarihi { get; set; }
        public EnumSozlesmeTuru EnumSozlesmeTuru { get; set; }
        public decimal SozlesmeBedeli { get; set; }
        public string Notlar { get; set; } = "";
        public bool? IsAktif { get; set; } // Changed to nullable bool

        // NEW FIELDS - 13 ADDED FIELDS
        public string SozlesmeKonusu { get; set; } = ""; // Alt yüklenicinin ne iş yapacağı kritik
        public EnumSozlesmeImzaDurumu EnumSozlesmeImzaDurumu { get; set; } // İmza durumu takibi
        public EnumDovizTuru EnumDovizTuru { get; set; } = EnumDovizTuru.TRY; // Döviz türü
        public EnumOdemeSekli EnumOdemeSekli { get; set; } // Ödeme şekli
        public int IsinSuresiGun { get; set; } // İş süresi planlaması kritik
        public DateTime? YerTeslimTarihi { get; set; } // İşe başlama tarihi
        public decimal AvansTutariYuzde { get; set; } // Avans yüzdesi
        public decimal AvansKesintisiYuzde { get; set; } // Avans kesinti yüzdesi
        public EnumTeminatTuru EnumKesinTeminatTuru { get; set; } // Kesin teminat türü
        public DateTime? KesinTeminatTarihi { get; set; } // Kesin teminat tarihi
        public decimal KesinTeminatTutari { get; set; } // Kesin teminat tutarı
        public EnumTeminatTuru EnumAvansTeminatTuru { get; set; } // Avans teminatı (varsa)
        public DateTime? AvansTeminatTarihi { get; set; } // Avans teminat tarihi

        // Navigation properties
        public Sozlesme Sozlesme { get; set; }
        public Tedarikci Tedarikci { get; set; }
        public ICollection<AltYukleniciPozAtama> AltYukleniciPozAtamas { get; set; }

        // NEW: PozMetraj collection
        public ICollection<PozMetraj> PozMetrajs { get; set; } = new List<PozMetraj>();

        // Helper property to get the actual active status
        public bool IsActive => IsAktif ?? true;

        // Helper properties for calculated values
        public decimal AvansTutari => SozlesmeBedeli * AvansTutariYuzde / 100;
        public decimal AvansKesintisi => SozlesmeBedeli * AvansKesintisiYuzde / 100;
        public DateTime? AvansTeminatBitisTarihi => AvansTeminatTarihi?.AddYears(1); // Default 1 year
        public DateTime? KesinTeminatBitisTarihi => KesinTeminatTarihi?.AddYears(1); // Default 1 year
    }
}