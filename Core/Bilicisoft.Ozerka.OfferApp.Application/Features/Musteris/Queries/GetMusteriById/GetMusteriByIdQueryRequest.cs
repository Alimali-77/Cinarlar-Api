using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusteriById
{
    public class GetMusteriByIdQueryRequest : IRequest<GetMusteriByIdQueryResponse>
    {
        public long Id { get; set; }
    }

}
