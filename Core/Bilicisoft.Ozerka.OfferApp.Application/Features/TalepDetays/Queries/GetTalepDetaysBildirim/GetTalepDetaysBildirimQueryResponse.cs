using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepDetays;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDetays.Queries.GetTalepDetaysBildirim
{
    public class GetTalepDetaysBildirimQueryResponse
    {
        public List<TalepDetayBildirimListVM> TalepDetays { get; set; }
        public int TotalCount { get; set; }
    }
}
