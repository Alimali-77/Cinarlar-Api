using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeFilter
{
    public class GetProjeFilterQueryResponse
    {

        public int TotalCount { get; set; }
        public List<ProjeListVM> Datas { get; set; }
    }
}