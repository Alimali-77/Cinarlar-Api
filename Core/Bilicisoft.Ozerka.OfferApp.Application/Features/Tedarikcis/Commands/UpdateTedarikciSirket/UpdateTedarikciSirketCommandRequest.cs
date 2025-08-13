using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.UpdateTedarikciSirket
{
    public class UpdateTedarikciSirketCommandRequest : IRequest<SingleResponse<UpdateTedarikciSirketCommandResponse>>
    {
        public long TedarikciId { get; set; }
        public List<long> SirketIds { get; set; }
    }
}