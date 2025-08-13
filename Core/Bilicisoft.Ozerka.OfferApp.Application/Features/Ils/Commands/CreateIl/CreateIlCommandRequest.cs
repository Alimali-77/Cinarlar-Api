using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.CreateIl
{
    public class CreateIlCommandRequest : IRequest<CreateIlCommandResponse>
    {
        public string SehirName { get; set; }
    }
}