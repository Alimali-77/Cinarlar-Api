using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.DeleteKlasor
{
    public class DeleteKlasorCommandRequest : IRequest<DeleteKlasorCommandResponse>
    {
        public long ProjeId { get; set; }
        public string KlasorYolu { get; set; }
    }
}