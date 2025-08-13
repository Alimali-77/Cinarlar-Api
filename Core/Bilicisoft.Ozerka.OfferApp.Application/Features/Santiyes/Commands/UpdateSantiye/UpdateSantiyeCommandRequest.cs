using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Commands.UpdateSantiye
{
    public class UpdateSantiyeCommandRequest : SantiyeUpdateModel, IRequest<SingleResponse<UpdateSantiyeCommandResponse>>
    {
    }
}
