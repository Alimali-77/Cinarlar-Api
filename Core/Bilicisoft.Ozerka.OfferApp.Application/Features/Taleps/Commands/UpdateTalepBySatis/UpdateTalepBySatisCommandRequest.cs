using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.UpdateTalepBySatis
{
    public class UpdateTalepBySatisCommandRequest : TalepTeklifUpdateModel, IRequest<SingleResponse<UpdateTalepBySatisCommandResponse>>
    {
        public long Id { get; set; }
    }
}
