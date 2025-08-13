using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.UpdateTalep
{
    public class UpdateTalepCommandRequest : TalepUpdateModel, IRequest<SingleResponse<UpdateTalepCommandResponse>>
    {

    }
}
