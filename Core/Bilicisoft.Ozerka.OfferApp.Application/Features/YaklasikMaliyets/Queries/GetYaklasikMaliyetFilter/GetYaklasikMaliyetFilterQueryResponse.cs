using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetYaklasikMaliyetFilter
{
    public class GetYaklasikMaliyetFilterQueryResponse{

        public int TotalCount { get; set; }
        public List<YaklasikMaliyetListVM> Datas { get; set; }
    }    
}