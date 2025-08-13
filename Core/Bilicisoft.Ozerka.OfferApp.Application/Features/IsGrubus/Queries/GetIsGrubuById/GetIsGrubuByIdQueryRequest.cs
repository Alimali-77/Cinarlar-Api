// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\IsGrubus\Queries\GetIsGrubuById\GetIsGrubuByIdQueryRequest.cs
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuById
{
    public class GetIsGrubuByIdQueryRequest : IRequest<GetIsGrubuByIdQueryResponse>
    {
        public long Id { get; set; }
    }
}