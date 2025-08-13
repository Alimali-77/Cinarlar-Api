using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Commands.CreateOrUpdateTalepGider
{
    public class CreateOrUpdateTalepGiderCommandRequest : IRequest<SingleResponse<CreateOrUpdateTalepGiderCommandResponse>>
    {
        public long Id { get; set; }
        public long TalepId { get; set; }
        public long? TedarikciId { get; set; }
        public long? TalepTeklifId { get; set; }
        public EnumGider EnumGider { get; set; }
        public string Aciklama { get; set; }
        public float Tutar { get; set; }
    }
}
