using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.DeleteTalepMalzeme
{
    public class DeleteTalepMalzemeCommandRequest : IRequest<SingleResponse<DeleteTalepMalzemeCommandResponse>>
    {
        public long Id { get; set; }
    }
}
