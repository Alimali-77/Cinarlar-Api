using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ihales;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IhaleDokumans.Queries.GetIhaleDokumansByIhaleId
{
    public class GetIhaleDokumansByIhaleIdQueryResponse
    {

        public List<IhaleDokumanVM> Dokumanlar { get; set; }
    }
}
