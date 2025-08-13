// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\BulkSavePozMetrajHesaplama\BulkSavePozMetrajHesaplamaCommandResponse.cs
namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.BulkSavePozMetrajHesaplama
{
    public class BulkSavePozMetrajHesaplamaCommandResponse
    {
        public bool IsSuccess { get; set; }
        public decimal CalculatedMiktar { get; set; }
        public string ErrorMessage { get; set; } = "";
    }
}