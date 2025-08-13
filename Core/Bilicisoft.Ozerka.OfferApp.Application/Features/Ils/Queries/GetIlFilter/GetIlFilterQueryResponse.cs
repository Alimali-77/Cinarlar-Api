using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ils;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Queries.GetIlFilter
{
    public class GetIlFilterQueryResponse
    {
        public int TotalCount { get; set; }
        public List<IlListVM> Datas { get; set; }
    }
}