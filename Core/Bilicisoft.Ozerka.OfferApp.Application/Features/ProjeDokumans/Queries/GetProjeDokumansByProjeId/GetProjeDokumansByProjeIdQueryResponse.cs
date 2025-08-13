using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Queries.GetProjeDokumansByProjeId
{
    public class GetProjeDokumansByProjeIdQueryResponse
    {
        public List<DokumanVM> Dokumanlar { get; set; }
    }
}