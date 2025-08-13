using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.DeleteProjeDokuman
{
    public class DeleteProjeDokumanCommandRequest : IRequest<DeleteProjeDokumanCommandResponse>
    {
        public long Id { get; set; }
    }
}