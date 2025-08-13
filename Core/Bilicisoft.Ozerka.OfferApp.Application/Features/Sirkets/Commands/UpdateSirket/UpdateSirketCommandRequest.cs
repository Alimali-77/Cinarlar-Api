
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Sirkets/Commands/UpdateSirket/UpdateSirketCommandRequest.cs
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.UpdateSirket
{
    public class UpdateSirketCommandRequest : IRequest<SingleResponse<UpdateSirketCommandResponse>>
    {
        public SirketUpdateModel Model { get; set; }
    }
}