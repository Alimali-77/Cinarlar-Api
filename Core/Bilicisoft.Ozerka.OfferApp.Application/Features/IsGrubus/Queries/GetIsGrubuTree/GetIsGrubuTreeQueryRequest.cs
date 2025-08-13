
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuTree
{
    public class GetIsGrubuTreeQueryRequest : IRequest<GetIsGrubuTreeQueryResponse>
    {
        public long ProjeId { get; set; }
    }
}