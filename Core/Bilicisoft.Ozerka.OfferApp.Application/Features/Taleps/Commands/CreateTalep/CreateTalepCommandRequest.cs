using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.CreateTalep
{
    public class CreateTalepCommandRequest : TalepCreateModel, IRequest<SingleResponse<CreateTalepCommandResponse>>
    {

    }
}
