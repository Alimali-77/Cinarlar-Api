using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuFilter
{
    public class GetIsGrubuFilterQueryRequest : IRequest<GetIsGrubuFilterQueryResponse>
    {
        public int Page { get; set; }
        public int Size { get; set; }
        public IsGrubuSearchModel SearchModel { get; set; }
    }
}