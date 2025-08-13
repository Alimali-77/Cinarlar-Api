// src\Core\Bilicisoft.Ozerka.OfferApp.Domain\Entities\AltYukleniciPozAtama.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class AltYukleniciPozAtama : BaseEntity
    {
        public long AltYukleniciSozlesmeId { get; set; }
        public long PozMetrajId { get; set; }
        public long? IsGrubuId { get; set; }

        public decimal BirimFiyat { get; set; }
        public decimal Miktar { get; set; }
        public decimal ToplamTutar { get; set; }

        public decimal OriginalBirimFiyat { get; set; }
        public decimal OriginalMiktar { get; set; }
        public decimal KalanMiktar { get; set; } // Remaining quantity in PozMetraj after assignment

        public DateTime AtamaTarihi { get; set; }
        public string Notlar { get; set; } = "";

        // Navigation properties
        public AltYukleniciSozlesme AltYukleniciSozlesme { get; set; }
        public PozMetraj PozMetraj { get; set; }
        public IsGrubu IsGrubu { get; set; }
    }
}