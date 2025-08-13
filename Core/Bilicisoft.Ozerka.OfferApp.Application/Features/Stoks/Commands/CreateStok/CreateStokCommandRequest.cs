using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Stoks;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Commands.CreateStok
{
    public class CreateStokCommandRequest : StokCreateModel, IRequest<SingleResponse<CreateStokCommandResponse>>
    {

    }
}
