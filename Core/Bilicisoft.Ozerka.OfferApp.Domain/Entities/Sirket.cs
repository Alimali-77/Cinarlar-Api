// File: Bilicisoft.Ozerka.OfferApp.Domain/Entities/Sirket.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Sirket : BaseEntity
    {
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string KisAd { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string VergiNo { get; set; }
        public string VergiDaire { get; set; }
        public string MersisNo { get; set; }

        // Path of the uploaded image (Logo)
        public string? LogoUrl { get; set; }

        // Relations
        public ICollection<DepoSirket> DepoSirkets { get; set; }
        public ICollection<SantiyeSirket> SantiyeSirkets { get; set; }
        public ICollection<Talep>? Taleps { get; set; }
        public ICollection<Malzeme>? Malzemes { get; set; }

        // Many-to-many relationship with Tedarikci
        public ICollection<SirketTedarikci>? SirketTedarikcis { get; set; }

        // Navigation property for Sozlesmes
        public ICollection<Sozlesme>? Sozlesmes { get; set; }

        // NEW: Navigation property for Projes
        public ICollection<Proje>? Projes { get; set; }
    }
}