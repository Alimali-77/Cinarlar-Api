using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Commands.DeleteTalepGider
{
    public class DeleteTalepGiderCommandRequest : IRequest<SingleResponse<DeleteTalepGiderCommandResponse>>
    {
        public long Id { get; set; }
    }
}
