using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.CreateTalepTedarikci
{
    public class CreateTalepTedarikciCommandRequest : IRequest<SingleResponse<CreateTalepTedarikciCommandResponse>>
    {
        public long TalepId { get; set; }
        public List<long> Tedarikcis { get; set; }
        public string? Email { get; set; }
        public bool IsTeklifEkle { get; set; } = false;
    }
}
