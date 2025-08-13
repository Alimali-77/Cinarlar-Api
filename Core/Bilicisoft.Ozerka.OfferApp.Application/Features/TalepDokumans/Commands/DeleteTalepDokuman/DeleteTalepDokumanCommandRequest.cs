using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDokumans.Commands.DeleteTalepDokuman
{
    public class DeleteTalepDokumanCommandRequest : IRequest<SingleResponse<DeleteTalepDokumanCommandResponse>>
    {
        public long Id { get; set; }
    }
}
