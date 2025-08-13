using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SozlesmeDokumans.Queries.GetSozlesmeDokumansBySozlesmeId
{
    public class GetSozlesmeDokumansBySozlesmeIdQueryResponse
    {
        public List<SozlesmeDokumanVM> Dokumanlar { get; set; }
    }
}