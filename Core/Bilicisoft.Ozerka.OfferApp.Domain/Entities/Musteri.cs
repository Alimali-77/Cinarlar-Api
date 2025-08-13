using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    // Represents a client in the Technical Office module
    public class Musteri : BaseEntity
    {
        public EnumMusteriTur EnumMusteriTur { get; set; } // Kamu, Kamu İştiraki, Vakıf, etc.
        public bool IsTuzel { get; set; } // Tüzel vs Gerçek
        public string Unvan { get; set; }
        public string KisaAd { get; set; }
        public string VergiTCNo { get; set; } // Made optional
        public string VergiDairesi { get; set; } // Made optional
        public string WebAdres { get; set; } = "";
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Ulke { get; set; } = "Türkiye";

        // For Turkey - use foreign keys
        public long? IlId { get; set; }
        public long? IlceId { get; set; }

        // For other countries - use strings
        public string Il { get; set; }
        public string Ilce { get; set; }

        public string Adres { get; set; }
        public bool IsEpostaGonderim { get; set; }
        public bool IsSmsGonderim { get; set; }
        public string GSMSirketi { get; set; } = "";

        // Navigation properties
        public ICollection<Proje> Projes { get; set; }
        public ICollection<MusteriYetkiliKisi> MusteriYetkiliKisis { get; set; }
        public Il IlNavigation { get; set; }
        public Ilce IlceNavigation { get; set; }
    }
}