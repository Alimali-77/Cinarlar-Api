using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Queries.GetPozMetrajsByYaklasikMaliyetId
{
    public class GetPozMetrajsByYaklasikMaliyetIdQueryResponse
    {
        public List<PozMetrajVM> pozMetrajlar { get; set; } // Changed to lowercase to match expected structure
    }
}