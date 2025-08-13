using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.MoveIsGrubu
{
    public class MoveIsGrubuCommandRequest : IRequest<MoveIsGrubuCommandResponse>
    {
        public long Id { get; set; }
        public long? NewParentId { get; set; }
        public int NewSira { get; set; }
    }
}