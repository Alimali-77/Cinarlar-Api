using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetYaklasikMaliyetFilter
{
    public class GetYaklasikMaliyetFilterQueryRequest : IRequest<GetYaklasikMaliyetFilterQueryResponse>
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public long ProjeId { get; set; }
        public string Query { get; set; }
    }
}