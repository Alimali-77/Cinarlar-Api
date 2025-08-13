using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetAllTedarikcis
{
    public class GetAllTedarikcisQueryRequest : IRequest<ListResponse<GetAllTedarikcisQueryResponse>>
    {
        // You could put optional filter parameters here if you like,
        // but for truly "all" Tedarikcis, we keep it empty.
    }
}
