using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.SetPrimarySirketTedarikci
{
    public class SetPrimarySirketTedarikciCommandRequest : IRequest<SingleResponse<SetPrimarySirketTedarikciCommandResponse>>
    {
        public long Id { get; set; }
    }
}
