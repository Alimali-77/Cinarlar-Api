using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Queries.GetTalepGiderFilter
{
    public class GetTalepGiderFilterQueryResponse
    {
        public DateTime EklemeTarih { get; set; }
        public long TalepId { get; set; }
        public long Id { get; set; }
        public EnumGider EnumGider { get; set; }
        public string Aciklama { get; set; }
        public float Tutar { get; set; }
    }
}
