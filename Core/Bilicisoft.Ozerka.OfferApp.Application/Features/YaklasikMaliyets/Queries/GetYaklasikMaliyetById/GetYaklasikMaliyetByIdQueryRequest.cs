using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetYaklasikMaliyetById
{
    public class GetYaklasikMaliyetByIdQueryRequest : IRequest<GetYaklasikMaliyetByIdQueryResponse>
    {
        public long Id { get; set; }
    }
}