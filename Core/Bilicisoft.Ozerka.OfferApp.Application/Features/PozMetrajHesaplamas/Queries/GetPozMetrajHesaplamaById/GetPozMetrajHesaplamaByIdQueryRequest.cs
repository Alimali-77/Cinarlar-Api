// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Queries\GetPozMetrajHesaplamaById\GetPozMetrajHesaplamaByIdQueryRequest.cs
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Queries.GetPozMetrajHesaplamaById
{
    public class GetPozMetrajHesaplamaByIdQueryRequest : IRequest<GetPozMetrajHesaplamaByIdQueryResponse>
    {
        public long Id { get; set; }
    }
}