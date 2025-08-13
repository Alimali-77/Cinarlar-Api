using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Commands.UpdateIdare
{
    public class UpdateIdareCommandRequest : IRequest<SingleResponse<UpdateIdareCommandResponse>>
    {
        public long Id { get; set; }
        public string Ad { get; set; }
    }
}
