using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.DeleteTalep
{
    public class DeleteTalepCommandRequest : IRequest<SingleResponse<DeleteTalepCommandResponse>>
    {
        public long Id { get; set; }
    }
}
