using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class DigerGider : BaseEntity
    {
        public long YaklasikMaliyetId { get; set; }
        public EnumGiderTuru EnumGiderTuru { get; set; } // İdari, Şantiye, Personel, Araç
        public string GiderAdi { get; set; }
        public string GiderKodu { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public decimal Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public int Sure { get; set; } // Period in days or months
        public decimal Tutar { get; set; }

        // Navigation property
        public YaklasikMaliyet YaklasikMaliyet { get; set; }
    }
}
