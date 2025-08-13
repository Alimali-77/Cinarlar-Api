using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Queries.GetPozMetrajTaleps
{
    public class GetPozMetrajTalepsQueryResponse
    {
        public List<PozMetrajTalepVM> PozMetrajTaleps { get; set; }
    }
}