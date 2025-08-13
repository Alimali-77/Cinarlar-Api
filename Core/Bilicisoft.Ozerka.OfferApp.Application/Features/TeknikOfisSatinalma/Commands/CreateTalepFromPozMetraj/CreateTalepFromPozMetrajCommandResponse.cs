using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Commands.CreateTalepFromPozMetraj
{
    public class CreateTalepFromPozMetrajCommandResponse
    {

        public bool IsSuccess { get; set; }
        public List<PozMetrajTalepVM> PozMetrajTaleps { get; set; }
    }
}