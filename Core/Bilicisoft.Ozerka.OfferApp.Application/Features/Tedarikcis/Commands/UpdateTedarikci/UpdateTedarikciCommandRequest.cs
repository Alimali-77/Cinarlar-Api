using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.UpdateTedarikci
{
    public class UpdateTedarikciCommandRequest : TedarikciUpdateModel, IRequest<SingleResponse<UpdateTedarikciCommandResponse>>
    {
    }
}