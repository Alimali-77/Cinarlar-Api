using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetAssociatedTedarikcis
{
    public class GetAssociatedTedarikcisQueryRequest : IRequest<ListResponse<GetAssociatedTedarikcisQueryResponse>>
    {
        public long SirketId { get; set; }
    }
}