using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.CreateTalepMalzeme
{
    public class CreateTalepMalzemeRequest : TalepMalzemeCreateModel, IRequest<SingleResponse<CreateTalepMalzemeResponse>>
    {
        public string TextMiktar { get; set; }
        public long Id { get; set; }
    }
}
