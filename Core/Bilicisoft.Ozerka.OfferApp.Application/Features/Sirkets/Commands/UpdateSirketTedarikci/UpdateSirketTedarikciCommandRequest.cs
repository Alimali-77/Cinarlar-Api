using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.UpdateSirketTedarikci
{
    public class UpdateSirketTedarikciCommandRequest : IRequest<SingleResponse<UpdateSirketTedarikciCommandResponse>>
    {
        public long SirketId { get; set; }
        public List<long> TedarikciIds { get; set; }
    }
}
