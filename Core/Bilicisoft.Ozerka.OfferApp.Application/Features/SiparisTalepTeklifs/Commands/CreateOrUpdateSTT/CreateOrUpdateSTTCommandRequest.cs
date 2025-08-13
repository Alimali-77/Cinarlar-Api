using Bilicisoft.Ozerka.OfferApp.Application.DTOs.SiparisTalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Commands.CreateOrUpdateSTT
{
    public class CreateOrUpdateSTTCommandRequest : SiparisTalepTeklifCreateOrUpdateModel, IRequest<SingleResponse<CreateOrUpdateSTTCommandResponse>>
    {
        public bool IsDurum { get; set; } = false;
    }
}
