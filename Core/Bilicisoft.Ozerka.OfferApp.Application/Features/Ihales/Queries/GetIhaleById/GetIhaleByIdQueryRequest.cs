using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Queries.GetIhaleById
{

    public class GetIhaleByIdQueryRequest : IRequest<GetIhaleByIdQueryResponse>
    {
        public long Id { get; set; }
    }

}