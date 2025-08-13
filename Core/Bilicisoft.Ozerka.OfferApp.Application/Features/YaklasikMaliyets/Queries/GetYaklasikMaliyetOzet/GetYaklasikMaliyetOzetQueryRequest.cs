using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetYaklasikMaliyetOzet
{
    public class GetYaklasikMaliyetOzetQueryRequest : IRequest<GetYaklasikMaliyetOzetQueryResponse>
    {
        public long YaklasikMaliyetId { get; set; }
    }
}