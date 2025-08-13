
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Sirkets/Commands/DeleteSirket/DeleteSirketCommandRequest.cs
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.DeleteSirket
{
    public class DeleteSirketCommandRequest : IRequest<SingleResponse<DeleteSirketCommandResponse>>
    {
        public long Id { get; set; }
    }
}
