using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUsers
{
    public class GetUsersQueryRequest : IRequest<ListResponse<GetUsersQueryResponse>>
    {
        public EnumRol EnumRol { get; set; } = EnumRol.Kullanici;
    }
}
