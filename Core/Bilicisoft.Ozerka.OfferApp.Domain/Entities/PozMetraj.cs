// src\Core\Bilicisoft.Ozerka.OfferApp.Domain\Entities\PozMetraj.cs
using System;
using System.Collections.Generic;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class PozMetraj : BaseEntity
    {
        // NEW: PozMetraj type to determine if it belongs to YaklasikMaliyet or AltYukleniciSozlesme
        public EnumPozMetrajTuru EnumPozMetrajTuru { get; set; } = EnumPozMetrajTuru.YaklasikMaliyet;

        // UPDATED: Made nullable to support both types
        public long? YaklasikMaliyetId { get; set; }

        // NEW: Support for AltYukleniciSozlesme
        public long? AltYukleniciSozlesmeId { get; set; }

        public long? PozId { get; set; }
        public long? IsGrubuId { get; set; }
        public string PozNo { get; set; } = "";
        public string ImalatinCinsi { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public bool IsElleGiris { get; set; }

        // Existing Satinalma columns (used by Satin Alma department)
        public decimal? SatinalmaIscilik { get; set; }
        public decimal? SatinalmaNakliye { get; set; }
        public decimal? SatinalmaMontaj { get; set; }
        public decimal? SatinalmaToplamFiyat { get; set; }

        // Teknik Ofis columns
        public decimal? IscilikNakliyeMontaj { get; set; } // Combined labor/transport/assembly cost
        public decimal? Malzeme { get; set; } // Material cost

        public decimal? SecilenFiyat { get; set; }

        // UPDATED: Contractor profit now applies to Ham Maliyet, not Yaklaşık Maliyet
        public decimal? MuteahhitKari { get; set; }

        // UPDATED: Two separate cost calculations - NO COMBINING
        public decimal? ToplamYaklasikMaliyet { get; set; } // miktar * birimFiyat - NO contractor profit
        public decimal? ToplamHamMaliyet { get; set; } // miktar * (iscilikNakliyeMontaj + malzeme) - NO contractor profit
        public decimal? ToplamHamMaliyetWithKar { get; set; } // ToplamHamMaliyet + MuteahhitKari

        // REMOVED: ToplamTutar - NO MORE COMBINING!

        public string Mahal { get; set; } = "";
        public long? TalepId { get; set; }
        public bool IsSatinalmaGonderildi { get; set; } = false;

        // Navigation properties
        public YaklasikMaliyet? YaklasikMaliyet { get; set; }
        public AltYukleniciSozlesme? AltYukleniciSozlesme { get; set; }
        public Poz? Poz { get; set; }
        public IsGrubu? IsGrubu { get; set; }
        public Talep? Talep { get; set; }
        public ICollection<PozMetrajHesaplama> PozMetrajHesaplamalari { get; set; } = new List<PozMetrajHesaplama>();

        // Helper properties
        public bool IsYaklasikMaliyet => EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet;
        public bool IsAltYukleniciSozlesme => EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme;

        // Get the parent ID regardless of type
        public long GetParentId()
        {
            return EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet
                ? (YaklasikMaliyetId ?? 0)
                : (AltYukleniciSozlesmeId ?? 0);
        }

        // Validation helper
        public bool IsValidConfiguration()
        {
            if (EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet)
            {
                return YaklasikMaliyetId.HasValue && YaklasikMaliyetId > 0 && !AltYukleniciSozlesmeId.HasValue;
            }
            else if (EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme)
            {
                return AltYukleniciSozlesmeId.HasValue && AltYukleniciSozlesmeId > 0 && !YaklasikMaliyetId.HasValue;
            }
            return false;
        }
    }
}