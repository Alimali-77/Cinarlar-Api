using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.UpdateIsGrubu
{
    public class UpdateIsGrubuCommandRequest : IRequest<UpdateIsGrubuCommandResponse>
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public long? ParentId { get; set; }
        public string Ad { get; set; } = "";
        public string Kod { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public int Sira { get; set; } = 0;
    }
}