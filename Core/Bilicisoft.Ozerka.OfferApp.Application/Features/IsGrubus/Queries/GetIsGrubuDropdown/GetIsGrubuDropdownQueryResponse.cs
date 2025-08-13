using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuDropdown
{
    public class GetIsGrubuDropdownQueryResponse
    {
        public List<IsGrubuDropdownVM> IsGrublari { get; set; } = new List<IsGrubuDropdownVM>();
    }
}