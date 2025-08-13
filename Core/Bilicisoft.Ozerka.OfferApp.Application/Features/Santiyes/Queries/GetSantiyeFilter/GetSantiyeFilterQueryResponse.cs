using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeFilter
{
    public class GetSantiyeFilterQueryResponse
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public string UserAdSoyad { get; set; }
        public DateTime RuhsatTarih { get; set; }
        public string RuhsatNo { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public DateTime EklemeTarih { get; set; }
        public DateTime? GuncellemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }
}
