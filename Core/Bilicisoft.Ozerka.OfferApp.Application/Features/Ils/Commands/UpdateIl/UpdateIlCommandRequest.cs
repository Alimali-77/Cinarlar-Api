using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.UpdateIl
{
    public class UpdateIlCommandRequest : IRequest<UpdateIlCommandResponse>
    {
        public long Id { get; set; }
        public string SehirName { get; set; }
    }
}