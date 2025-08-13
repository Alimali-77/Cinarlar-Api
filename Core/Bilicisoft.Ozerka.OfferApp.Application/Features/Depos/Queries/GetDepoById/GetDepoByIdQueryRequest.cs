using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoById
{
    public class GetDepoByIdQueryRequest : IRequest<SingleResponse<GetDepoByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}
