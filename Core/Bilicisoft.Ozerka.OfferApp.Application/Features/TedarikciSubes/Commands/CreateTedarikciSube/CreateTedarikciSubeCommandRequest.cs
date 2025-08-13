using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciSubes;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Commands.CreateTedarikciSube
{
    public class CreateTedarikciSubeCommandRequest : TedarikciSubeCreateModel, IRequest<SingleResponse<CreateTedarikciSubeCommandResponse>>
    {
    }
}
