using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciKisis;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Commands.CreateTedarikciKisi
{
    public class CreateTedarikciKisiCommandRequest : TedarikciKisiCreateModel, IRequest<SingleResponse<CreateTedarikciKisiCommandResponse>>
    {
    }
}
