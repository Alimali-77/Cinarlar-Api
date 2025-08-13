using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Queries.GetSozlesmeFilter
{
    public class GetSozlesmeFilterQueryRequest : IRequest<GetSozlesmeFilterQueryResponse>
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public long? ProjeId { get; set; }
        public string Query { get; set; }
        public long? SirketId { get; set; }
        public long? TaserconId { get; set; }
    }
}