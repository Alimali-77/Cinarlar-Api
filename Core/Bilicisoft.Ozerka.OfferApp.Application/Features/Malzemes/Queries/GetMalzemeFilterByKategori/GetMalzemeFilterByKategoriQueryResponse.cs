using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilterByKategori
{
    public class GetMalzemeFilterByKategoriQueryResponse
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public string KategoriAd { get; set; }
        public long? SirketId { get; set; } // New property
        public string? SirketAd { get; set; } // New property
        public System.DateTime? EklemeTarih { get; set; }
        public System.DateTime? GuncellemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
        public bool IsFavori { get; set; } = false;
    }
}