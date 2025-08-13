using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.DeleteIl;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.DeleteIlce
{
    public class DeleteIlceCommandRequest : IRequest<DeleteIlceCommandResponse>
    {
        public long Id { get; set; }
    }
}