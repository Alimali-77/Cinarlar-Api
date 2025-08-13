// src\Core\Bilicisoft.Ozerka.OfferApp.Domain\Entities\PozMetrajHesaplama.cs
using System;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class PozMetrajHesaplama : BaseEntity
    {
        public long PozMetrajId { get; set; }
        public string Aciklama { get; set; } = "";
        public decimal Adet { get; set; }
        public decimal Boy { get; set; }
        public decimal En { get; set; }
        public decimal Yukseklik { get; set; }
        public decimal Azi { get; set; } // Calculated: Adet * Boy * En * Yukseklik
        public bool IsMinha { get; set; } // Auto-calculated based on Aciklama containing "minha"
        public int Sira { get; set; } // Order

        // Navigation property
        public PozMetraj? PozMetraj { get; set; }
    }
}