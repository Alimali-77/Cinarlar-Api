// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\UpdatePozMetrajHesaplama\UpdatePozMetrajHesaplamaCommandResponse.cs
namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.UpdatePozMetrajHesaplama
{
    public class UpdatePozMetrajHesaplamaCommandResponse
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; } = "";
    }
}