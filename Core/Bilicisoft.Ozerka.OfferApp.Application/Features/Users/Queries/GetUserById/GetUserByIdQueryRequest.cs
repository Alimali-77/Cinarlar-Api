using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUserById
{
    public class GetUserByIdQueryRequest : IRequest<SingleResponse<GetUserByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}
