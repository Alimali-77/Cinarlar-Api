using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetStokByMalzemeAndDepo
{
    public class GetStokByMalzemeAndDepoQueryRequest : IRequest<ListResponse<GetStokByMalzemeAndDepoQueryResponse>>
    {
        public long DepoId { get; set; }
        public long MalzemeId { get; set; }
    }
}
