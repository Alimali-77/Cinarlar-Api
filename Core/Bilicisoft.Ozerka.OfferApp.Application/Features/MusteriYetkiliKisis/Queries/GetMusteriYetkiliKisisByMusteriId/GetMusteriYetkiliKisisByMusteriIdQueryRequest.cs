using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Queries.GetMusteriYetkiliKisisByMusteriId
{
    public class GetMusteriYetkiliKisisByMusteriIdQueryRequest : IRequest<List<GetMusteriYetkiliKisisByMusteriIdQueryResponse>>
    {
        public long MusteriId { get; set; }
    }
}