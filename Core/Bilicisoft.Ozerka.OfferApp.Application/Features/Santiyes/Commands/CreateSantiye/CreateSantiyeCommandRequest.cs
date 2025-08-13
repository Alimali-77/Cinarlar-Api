using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Commands.CreateSantiye
{
    public class CreateSantiyeCommandRequest : SantiyeCreateModel, IRequest<SingleResponse<CreateSantiyeCommandResponse>>
    {
    }
}
