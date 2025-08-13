using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Queries.GetAltYukleniciPozAtamasByAltYukleniciSozlesmeId
{
    public class GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryResponse{

        public List<AltYukleniciPozAtamaListVM> PozAtamalar { get; set; }
    }    
}