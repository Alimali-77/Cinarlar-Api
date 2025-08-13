using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ihales;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Queries.GetIhaleFilter
{
    public class GetIhaleFilterQueryResponse
    {

        public int TotalCount { get; set; }
        public List<IhaleListVM> Datas { get; set; }
    }
}