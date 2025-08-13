using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.UserNots.Queries.GetUserNots
{
    public class GetUserNotsQueryRequest : IRequest<ListResponse<GetUserNotsQueryResponse>>
    {
        public int Ay { get; set; }
    }
}
