using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetTeknikOfisUsers
{
    public class GetTeknikOfisUsersQueryRequest : IRequest<ListResponse<GetTeknikOfisUsersQueryResponse>>
    {
        // No parameters needed since we're specifically targeting TeknikOfisUzmani and TeknikOfisMuduru roles
    }
}