using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Commands.CreateTalepMalzemeDetayYorum
{
    public class CreateTalepMalzemeDetayYorumCommandRequest : IRequest<SingleResponse<CreateTalepMalzemeDetayYorumCommandResponse>>
    {
        public long TalepId { get; set; } // Şimdilik Bağlamadım
        public long TalepMalzemeId { get; set; } // Şimdilik Bağlamadım
        public string Aciklama { get; set; }
    }
}
