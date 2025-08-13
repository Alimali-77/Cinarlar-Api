using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.DeleteIl
{
    public class DeleteIlCommandRequest : IRequest<DeleteIlCommandResponse>
    {
        public long Id { get; set; }
    }
}