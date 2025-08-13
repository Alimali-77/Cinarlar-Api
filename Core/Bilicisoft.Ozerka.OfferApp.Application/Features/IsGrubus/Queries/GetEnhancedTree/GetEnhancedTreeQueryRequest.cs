// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\IsGrubus\Queries\GetEnhancedTree\GetEnhancedTreeQueryRequest.cs
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetEnhancedTree
{
    public class GetEnhancedTreeQueryRequest : IRequest<GetEnhancedTreeQueryResponse>
    {
        public long ProjeId { get; set; }
    }
}