using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Musteris;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusteriFilter
{
    public class GetMusteriFilterQueryResponse
    {
        public int TotalCount { get; set; }
        public List<MusteriListVM> Datas { get; set; }
    }
}