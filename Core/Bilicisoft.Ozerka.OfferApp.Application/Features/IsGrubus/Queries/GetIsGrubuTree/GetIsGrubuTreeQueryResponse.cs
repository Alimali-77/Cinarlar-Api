
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuTree
{
    public class GetIsGrubuTreeQueryResponse
    {
        public List<IsGrubuTreeVM> Tree { get; set; } = new List<IsGrubuTreeVM>();
    }
}