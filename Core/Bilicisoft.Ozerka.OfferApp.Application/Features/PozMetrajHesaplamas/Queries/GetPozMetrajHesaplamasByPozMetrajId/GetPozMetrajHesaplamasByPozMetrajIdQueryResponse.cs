// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Queries\GetPozMetrajHesaplamasByPozMetrajId\GetPozMetrajHesaplamasByPozMetrajIdQueryResponse.cs
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajHesaplamas;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Queries.GetPozMetrajHesaplamasByPozMetrajId
{
    public class GetPozMetrajHesaplamasByPozMetrajIdQueryResponse
    {
        public List<PozMetrajHesaplamaVM> Hesaplamalar { get; set; } = new();
        public decimal ToplamMiktar { get; set; }
        public bool IsSuccess { get; set; }
    }
}