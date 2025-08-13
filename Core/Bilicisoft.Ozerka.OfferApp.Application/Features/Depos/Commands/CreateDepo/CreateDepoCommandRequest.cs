using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Depos;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Commands.CreateDepo
{
    public class CreateDepoCommandRequest : DepoCreateModel, IRequest<SingleResponse<CreateDepoCommandResponse>>
    {
    }
}
