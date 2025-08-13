using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.SendToSatinalma
{
    public class SendToSatinalmaCommandResponse
    {
        public bool IsSuccess { get; set; }
        public List<PozMetrajSatinalmaVM> PozMetrajSatinalmas { get; set; }
    }
}