using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuStatistics
{
    public class GetIsGrubuStatisticsQueryHandler : IRequestHandler<GetIsGrubuStatisticsQueryRequest, GetIsGrubuStatisticsQueryResponse>
    {
        private readonly IIsGrubuService _isGrubuService;

        public GetIsGrubuStatisticsQueryHandler(IIsGrubuService isGrubuService)
        {
            _isGrubuService = isGrubuService;
        }

        public async Task<GetIsGrubuStatisticsQueryResponse> Handle(GetIsGrubuStatisticsQueryRequest request, CancellationToken cancellationToken)
        {
            var statistics = await _isGrubuService.GetStatisticsAsync(request.ProjeId, cancellationToken);

            return new GetIsGrubuStatisticsQueryResponse
            {
                Statistics = statistics
            };
        }
    }
}