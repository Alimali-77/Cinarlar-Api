// File: Bilicisoft.Ozerka.OfferApp.Application/Features/SirketTedarikcis/Commands/CreateSirketTedarikci/CreateSirketTedarikciCommandRequest.cs
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.SirketTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.CreateSirketTedarikci
{
    public class CreateSirketTedarikciCommandRequest : SirketTedarikciCreateModel, IRequest<SingleResponse<CreateSirketTedarikciCommandResponse>>
    {
    }
}