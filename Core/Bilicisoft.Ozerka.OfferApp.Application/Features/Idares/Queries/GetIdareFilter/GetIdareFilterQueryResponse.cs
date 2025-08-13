using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdareFilter
{
    public class GetIdareFilterQueryResponse
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public DateTime EklemeTarih { get; set; }
        public DateTime GuncellemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }
}
