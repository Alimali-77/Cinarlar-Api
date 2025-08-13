using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.DeleteSirketTedarikci
{
    public class DeleteSirketTedarikciCommandRequest : IRequest<SingleResponse<DeleteSirketTedarikciCommandResponse>>
    {
        public long Id { get; set; }
    }
}