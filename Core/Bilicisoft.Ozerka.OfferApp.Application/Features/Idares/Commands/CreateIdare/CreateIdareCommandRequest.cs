using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Commands.CreateIdare
{
    public class CreateIdareCommandRequest : IRequest<SingleResponse<CreateIdareCommandResponse>>
    {
        public string Ad { get; set; }
    }
}
