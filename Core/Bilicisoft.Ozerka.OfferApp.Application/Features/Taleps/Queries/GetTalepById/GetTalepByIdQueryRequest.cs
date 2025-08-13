using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepById
{
    public class GetTalepByIdQueryRequest : IRequest<SingleResponse<GetTalepByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}
