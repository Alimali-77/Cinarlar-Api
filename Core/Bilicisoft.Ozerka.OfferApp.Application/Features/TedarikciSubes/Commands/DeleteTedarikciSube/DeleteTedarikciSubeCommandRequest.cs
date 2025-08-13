using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Commands.DeleteTedarikciSube
{
    public class DeleteTedarikciSubeCommandRequest : IRequest<SingleResponse<DeleteTedarikciSubeCommandResponse>>
    {
        public long Id { get; set; }
    }
}
