using Bilicisoft.Ozerka.OfferApp.Application.DTOs.SirketTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.UpdateSirketTedarikci
{
    public class UpdateSirketTedarikciCommandRequest : SirketTedarikciUpdateModel, IRequest<SingleResponse<UpdateSirketTedarikciCommandResponse>>
    {
    }
}
