using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepDetailById
{
    public class GetTalepDetailByIdQueryRequest : IRequest<SingleResponse<GetTalepDetailByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}
