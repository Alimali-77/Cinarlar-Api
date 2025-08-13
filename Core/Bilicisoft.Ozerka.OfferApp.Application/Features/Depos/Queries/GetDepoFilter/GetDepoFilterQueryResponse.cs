using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoFilter
{
    public class GetDepoFilterQueryResponse
    {
        public long Id { get; set; }
        public string DepoSorumlusu { get; set; }
        public string Kod { get; set; }
        public string Ad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public string Aciklama { get; set; }
        public DateTime EklemeTarih { get; set; }
        public DateTime? GuncellemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }
}
