using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.DeleteIsGrubu
{
    public class DeleteIsGrubuCommandRequest : IRequest<DeleteIsGrubuCommandResponse>
    {
        public long Id { get; set; }
    }
}