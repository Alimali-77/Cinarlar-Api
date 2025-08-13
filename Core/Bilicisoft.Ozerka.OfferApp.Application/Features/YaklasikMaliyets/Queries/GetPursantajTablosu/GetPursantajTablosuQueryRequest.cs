using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetPursantajTablosu
{

    public class GetPursantajTablosuQueryRequest : IRequest<GetPursantajTablosuQueryResponse>
    {
        public long YaklasikMaliyetId { get; set; }
    }
}