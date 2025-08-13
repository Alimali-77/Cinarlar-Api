// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\IsGrubus\Queries\GetEnhancedTree\GetEnhancedTreeQueryHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetEnhancedTree
{
    public class GetEnhancedTreeQueryHandler : IRequestHandler<GetEnhancedTreeQueryRequest, GetEnhancedTreeQueryResponse>
    {
        private readonly IIsGrubuService _isGrubuService;

        public GetEnhancedTreeQueryHandler(IIsGrubuService isGrubuService)
        {
            _isGrubuService = isGrubuService;
        }

        public async Task<GetEnhancedTreeQueryResponse> Handle(GetEnhancedTreeQueryRequest request, CancellationToken cancellationToken)
        {
            var tree = await _isGrubuService.GetEnhancedTreeByProjeIdAsync(request.ProjeId, cancellationToken);

            return new GetEnhancedTreeQueryResponse
            {
                Tree = tree
            };
        }
    }
}