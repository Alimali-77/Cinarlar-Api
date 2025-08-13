using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.CreateKlasor
{
    public class CreateKlasorCommandRequest : IRequest<CreateKlasorCommandResponse>
    {
        public long ProjeId { get; set; }
        public string KlasorYolu { get; set; }
        public string KlasorAdi { get; set; }
    }
}