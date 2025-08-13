using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.DeletePozMetraj
{
    public class DeletePozMetrajCommandRequest : IRequest<DeletePozMetrajCommandResponse>
    {
        public long Id { get; set; }
    }
}