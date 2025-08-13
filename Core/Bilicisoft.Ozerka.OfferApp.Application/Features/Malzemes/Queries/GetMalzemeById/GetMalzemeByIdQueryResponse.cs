using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeById
{
    public class GetMalzemeByIdQueryResponse
    {
        public long Id { get; set; }
        public long KategoriId { get; set; }
        public long? SirketId { get; set; } // New property
        public string? SirketAd { get; set; } // New property for displaying company name
        public string Ad { get; set; }
        public string Kod { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public string? Marka { get; set; }
        public string? Mensei { get; set; }
        public string? Uzunluk { get; set; }
        public string? Agirlik { get; set; }
        public string? Yukseklik { get; set; }
        public string? Genislik { get; set; }
        public long UstKategoriId { get; set; }
        public bool IsFavori { get; set; } = false;
    }
}