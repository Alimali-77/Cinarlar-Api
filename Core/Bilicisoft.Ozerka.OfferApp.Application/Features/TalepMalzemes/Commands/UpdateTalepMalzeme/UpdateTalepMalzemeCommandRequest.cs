using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.UpdateTalepMalzeme
{
    public class UpdateTalepMalzemeCommandRequest : TalepMalzemeUpdateModel, IRequest<SingleResponse<UpdateTalepMalzemeCommandResponse>>
    {
        public string TextMiktar { get; set; }
        public long Id { get; set; }
    }
}
