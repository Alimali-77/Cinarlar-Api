using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuDropdown
{
    public class GetIsGrubuDropdownQueryRequest : IRequest<GetIsGrubuDropdownQueryResponse>
    {
        public long ProjeId { get; set; }
    }
}