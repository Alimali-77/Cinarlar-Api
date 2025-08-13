using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SozlesmeDokumans.Commands.DeleteSozlesmeDokuman
{
    public class DeleteSozlesmeDokumanCommandRequest : IRequest<DeleteSozlesmeDokumanCommandResponse>
    {
        public long Id { get; set; }
    }
}