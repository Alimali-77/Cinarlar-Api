using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Malzemes;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Commands.UpdateMalzeme
{
    public class UpdateMalzemeCommandRequest : MalzemeUpdateModel, IRequest<SingleResponse<UpdateMalzemeCommandResponse>>
    {
    }
}
