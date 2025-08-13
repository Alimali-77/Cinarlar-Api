using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Queries.GetIlFilter
{
    public class GetIlFilterQueryRequest : IRequest<GetIlFilterQueryResponse>
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public string Query { get; set; }
    }
}