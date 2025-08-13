using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuStatistics
{
    public class GetIsGrubuStatisticsQueryRequest : IRequest<GetIsGrubuStatisticsQueryResponse>
    {
        public long ProjeId { get; set; }
    }
}