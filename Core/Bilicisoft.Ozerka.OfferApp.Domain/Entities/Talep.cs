using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Talep : BaseEntity
    {
        public long? UstTalepId { get; set; }
        public long SantiyeId { get; set; } // Talep yapan şantiye
        public long? SirketId { get; set; } // Fatura Bilgileri
        public long? DepoId { get; set; } // Teslimat Bilgileri
        public string TalepGuid { get; set; } = $"{Guid.NewGuid().ToString()}-{Guid.NewGuid().ToString()}";
        public string No { get; set; }
        public long TalepNo { get; set; } = 0;
        public string Ad { get; set; }
        public string Aciklama { get; set; } = "";
        public string? TeslimatYer { get; set; }
        public string? TeslimatAdres { get; set; }
        public string? TeslimatTelefon { get; set; }
        public long MailCount { get; set; } = 0;
        public DateTime? TeklifTarih { get; set; }
        public DateTime? TeklifSonTarih { get; set; }
        public DateTime Tarih { get; set; } 
        public DateTime SonTarih { get; set; }
        public bool IsSms { get; set; }
        public bool IsMail { get; set; }
        public EnumTalepDurum EnumTalepDurum { get; set; }
        public EnumTalepTip EnumTalepTip { get; set; } = EnumTalepTip.TLP;
        public Santiye Santiye { get; set; }
        public Sirket? Sirket { get; set; }
        public Depo? Depo { get; set; }
        public Talep? Talep1 { get; set; }
        public ICollection<Talep>? Taleps { get; set; }
        public ICollection<TalepTedarikci> TalepTedarikcis { get; set; }
        public ICollection<TalepMalzeme> TalepMalzemes { get; set; }
        public ICollection<TalepDokuman> TalepDokumans { get; set; }
        public ICollection<TalepUser> TalepUsers { get; set; }
        public ICollection<TalepTeklif>? TalepTeklifs { get; set; }
        public ICollection<TalepGider>? TalepGiders { get; set; }
        public ICollection<TalepDetay> TalepDetays { get; set; }
        public ICollection<TalepNot> TalepNots { get; set; }
    }
}
