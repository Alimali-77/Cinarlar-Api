using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyesBySirketId
{
    public class GetSantiyesBySirketIdQueryRequest : IRequest<ListResponse<GetSantiyesBySirketIdQueryResponse>>
    {
        public long SirketId { get; set; }
    }
}