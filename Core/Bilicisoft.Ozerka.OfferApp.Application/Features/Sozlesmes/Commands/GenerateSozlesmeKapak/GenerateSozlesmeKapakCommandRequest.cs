using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Commands.GenerateSozlesmeKapak
{
    public class GenerateSozlesmeKapakCommandRequest : IRequest<GenerateSozlesmeKapakCommandResponse>
    {
        public long SozlesmeId { get; set; }
    }
}