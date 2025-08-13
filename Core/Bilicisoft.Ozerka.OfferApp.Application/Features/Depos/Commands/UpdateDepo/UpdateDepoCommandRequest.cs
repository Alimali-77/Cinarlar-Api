using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Depos;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Commands.UpdateDepo
{
    public class UpdateDepoCommandRequest : DepoUpdateModel, IRequest<SingleResponse<UpdateDepoCommandResponse>>
    {
    }
}
