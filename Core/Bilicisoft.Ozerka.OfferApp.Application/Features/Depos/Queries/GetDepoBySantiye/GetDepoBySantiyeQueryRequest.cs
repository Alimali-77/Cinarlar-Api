using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoBySantiye
{
    public class GetDepoBySantiyeQueryRequest : IRequest<ListResponse<GetDepoBySantiyeQueryResponse>>
    {
        public long SantiyeId { get; set; }
    }
}
