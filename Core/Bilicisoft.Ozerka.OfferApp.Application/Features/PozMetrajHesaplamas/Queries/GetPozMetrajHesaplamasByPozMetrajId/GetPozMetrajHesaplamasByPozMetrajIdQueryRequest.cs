// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Queries\GetPozMetrajHesaplamasByPozMetrajId\GetPozMetrajHesaplamasByPozMetrajIdQueryRequest.cs
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Queries.GetPozMetrajHesaplamasByPozMetrajId
{
    public class GetPozMetrajHesaplamasByPozMetrajIdQueryRequest : IRequest<GetPozMetrajHesaplamasByPozMetrajIdQueryResponse>
    {
        public long PozMetrajId { get; set; }
    }
}