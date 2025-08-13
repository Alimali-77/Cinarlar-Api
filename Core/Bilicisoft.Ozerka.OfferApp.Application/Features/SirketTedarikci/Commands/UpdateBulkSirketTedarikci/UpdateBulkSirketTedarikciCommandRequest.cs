using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.UpdateBulkSirketTedarikci
{
    public class UpdateBulkSirketTedarikciCommandRequest : IRequest<SingleResponse<UpdateBulkSirketTedarikciCommandResponse>>
    {
        public long EntityId { get; set; }
        public bool IsSirket { get; set; }
        public List<long> RelatedIds { get; set; }
    }
}
