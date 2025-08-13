using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Commands
{
    public class UpdateTMDCommandRequest : IRequest<SingleResponse<UpdateTMDCommandResponse>>
    {
        public long SiparisId { get; set; }
        public long Id { get; set; }
        public double GelenMiktar { get; set; }
    }
}
