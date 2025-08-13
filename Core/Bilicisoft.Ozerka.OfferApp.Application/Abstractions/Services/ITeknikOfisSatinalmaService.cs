using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITeknikOfisSatinalmaService
    {
        Task<List<PozMetrajTalepVM>> CreateTalepFromPozMetrajAsync(List<long> pozMetrajIds, CancellationToken cancellationToken);
        Task<List<PozMetrajTalepVM>> GetPozMetrajTalepsAsync(long talepId, CancellationToken cancellationToken);
        Task<bool> UpdatePozMetrajPricesFromTeklifAsync(long talepTeklifId, CancellationToken cancellationToken);
    }
}
