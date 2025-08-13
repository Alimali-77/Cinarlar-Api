// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\Ihales\Commands\CreateIhale\CreateIhaleCommandResponse.cs

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Commands.CreateIhale
{
    public class CreateIhaleCommandResponse
    {
        public bool IsSuccess { get; set; }
        public long Id { get; set; }
        public string Message { get; set; }
    }
}