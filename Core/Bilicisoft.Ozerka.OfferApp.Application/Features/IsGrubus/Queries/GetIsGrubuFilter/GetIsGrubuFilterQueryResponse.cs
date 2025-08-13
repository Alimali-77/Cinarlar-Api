using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuFilter
{
    public class GetIsGrubuFilterQueryResponse
    {
        public int TotalCount { get; set; }
        public List<IsGrubuListVM> Datas { get; set; } = new List<IsGrubuListVM>();
    }
}