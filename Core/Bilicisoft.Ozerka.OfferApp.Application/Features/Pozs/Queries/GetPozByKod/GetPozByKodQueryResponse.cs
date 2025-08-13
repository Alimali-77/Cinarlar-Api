using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Pozs;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozByKod
{
    public class GetPozByKodQueryResponse
    {
        public PozListVM? Poz { get; set; }
        public bool IsFound { get; set; }
        public string Message { get; set; } = "";
    }
}