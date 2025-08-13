using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Commands.DeleteDigerGider
{

    public class DeleteDigerGiderCommandRequest : IRequest<DeleteDigerGiderCommandResponse>
    {
        public long Id { get; set; }
    }
}