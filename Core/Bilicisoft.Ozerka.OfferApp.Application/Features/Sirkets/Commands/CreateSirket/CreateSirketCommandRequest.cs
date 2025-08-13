using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.CreateSirket
{
    public class CreateSirketCommandRequest : IRequest<SingleResponse<CreateSirketCommandResponse>>
    {
        public SirketCreateModel Model { get; set; }
    }
}
