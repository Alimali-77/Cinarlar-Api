using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Queries.GetSozlesmeFilter
{
    public class GetSozlesmeFilterQueryResponse
    {
        public int TotalCount { get; set; }
        public List<SozlesmeListVM> Datas { get; set; }
    }
}