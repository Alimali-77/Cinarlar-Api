using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ilces;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Queries.GetIlceFilter
{
    public class GetIlceFilterQueryResponse
    {
        public int TotalCount { get; set; }
        public List<IlceListVM> Datas { get; set; }
    }
}