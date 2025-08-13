using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Commands.UpdateTedarikciDokumans
{
    public class UpdateTedarikciDokumansCommandRequest : IRequest<SingleResponse<UpdateTedarikciDokumansCommandResponse>>
    {
        public long Id { get; set; }
        public string YetkiliIds { get; set; }
    }
}
