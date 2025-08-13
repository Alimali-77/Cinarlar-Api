using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Commands.DeleteTedarikciKisi
{
    public class DeleteTedarikciKisiCommandRequest : IRequest<SingleResponse<DeleteTedarikciKisiCommandResponse>>
    {
        public long Id { get; set; }
    }
}
