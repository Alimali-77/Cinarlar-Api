using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.DeleteTedarikci
{
    public class DeleteTedarikciCommandRequest : IRequest<SingleResponse<DeleteTedarikciCommandResponse>>
    {
        public long Id { get; set; }
    }
}