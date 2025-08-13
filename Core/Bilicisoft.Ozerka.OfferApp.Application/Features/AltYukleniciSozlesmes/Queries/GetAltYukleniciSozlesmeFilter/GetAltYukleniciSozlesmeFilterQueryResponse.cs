using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Queries.GetAltYukleniciSozlesmeFilter
{
    public class GetAltYukleniciSozlesmeFilterQueryResponse
    {
        public int TotalCount { get; set; }
        public List<AltYukleniciSozlesmeListVM> Datas { get; set; }
    }
}