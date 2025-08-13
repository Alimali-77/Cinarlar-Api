using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Pozs;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozFilter
{
    public class GetPozFilterQueryResponse
    {
        public int TotalCount { get; set; }
        public List<PozListVM> Datas { get; set; }
    }
}