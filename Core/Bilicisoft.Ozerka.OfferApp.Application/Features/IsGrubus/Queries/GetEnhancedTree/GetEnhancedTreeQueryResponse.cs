// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\IsGrubus\Queries\GetEnhancedTree\GetEnhancedTreeQueryResponse.cs
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetEnhancedTree
{
    public class GetEnhancedTreeQueryResponse
    {
        public List<IsGrubuEnhancedTreeVM> Tree { get; set; } = new List<IsGrubuEnhancedTreeVM>();
    }
}