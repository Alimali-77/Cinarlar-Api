// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Queries\GetPozMetrajsByParent\GetPozMetrajsByParentQueryResponse.cs
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Queries.GetPozMetrajsByParent
{
    public class GetPozMetrajsByParentQueryResponse
    {
        public List<PozMetrajVM> PozMetrajlar { get; set; } = new();
        public bool IsSuccess { get; set; } = true;
        public string ErrorMessage { get; set; } = "";
    }
}