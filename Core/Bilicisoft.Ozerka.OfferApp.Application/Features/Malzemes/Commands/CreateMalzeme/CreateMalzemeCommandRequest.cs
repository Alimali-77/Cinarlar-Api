using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Malzemes;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Commands.CreateMalzeme
{
    public class CreateMalzemeCommandRequest : MalzemeCreateModel, IRequest<SingleResponse<CreateMalzemeCommandResponse>>
    {

    }
}
