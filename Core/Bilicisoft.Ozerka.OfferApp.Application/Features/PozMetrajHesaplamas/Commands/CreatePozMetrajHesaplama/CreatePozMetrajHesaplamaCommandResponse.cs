// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\CreatePozMetrajHesaplama\CreatePozMetrajHesaplamaCommandResponse.cs
namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.CreatePozMetrajHesaplama
{
    public class CreatePozMetrajHesaplamaCommandResponse
    {
        public bool IsSuccess { get; set; }
        public long Id { get; set; }
        public string ErrorMessage { get; set; } = "";
    }
}