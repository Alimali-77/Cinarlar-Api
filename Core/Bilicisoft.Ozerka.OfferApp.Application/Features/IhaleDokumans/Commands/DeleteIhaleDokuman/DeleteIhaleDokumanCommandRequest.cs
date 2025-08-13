using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IhaleDokumans.Commands.DeleteIhaleDokuman
{
    public class DeleteIhaleDokumanCommandRequest : IRequest<DeleteIhaleDokumanCommandResponse>
    {
        public long Id { get; set; }
    }

}
