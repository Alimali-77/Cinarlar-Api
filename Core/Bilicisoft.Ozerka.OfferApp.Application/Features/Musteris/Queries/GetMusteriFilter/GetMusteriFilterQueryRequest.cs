using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusteriFilter
{
    public class GetMusteriFilterQueryRequest : IRequest<GetMusteriFilterQueryResponse>
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public string Query { get; set; }
    }
}