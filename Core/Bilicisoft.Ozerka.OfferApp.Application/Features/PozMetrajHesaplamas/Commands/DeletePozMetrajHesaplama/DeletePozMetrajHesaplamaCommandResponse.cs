// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\DeletePozMetrajHesaplama\DeletePozMetrajHesaplamaCommandResponse.cs
namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.DeletePozMetrajHesaplama
{
    public class DeletePozMetrajHesaplamaCommandResponse
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; } = "";
    }
}