using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.CreateTedarikci
{
    public class CreateTedarikciCommandRequest : TedarikciCreateModel, IRequest<SingleResponse<CreateTedarikciCommandResponse>>
    {
    }
}