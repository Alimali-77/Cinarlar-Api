// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Queries\GetPozMetrajHesaplamaById\GetPozMetrajHesaplamaByIdQueryResponse.cs
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajHesaplamas;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Queries.GetPozMetrajHesaplamaById
{
    public class GetPozMetrajHesaplamaByIdQueryResponse
    {
        public PozMetrajHesaplamaVM Hesaplama { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; } = "";
    }
}