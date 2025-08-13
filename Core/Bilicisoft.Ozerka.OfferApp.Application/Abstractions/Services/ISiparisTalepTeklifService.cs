using Bilicisoft.Ozerka.OfferApp.Application.DTOs.SiparisTalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ISiparisTalepTeklifService
    {
        Task<(int totalCount, List<SiparisTalepTeklifKontrolListDTO> datas)> GetSiparisKontrolListAsync(int page, int size, CancellationToken cancellationToken);
        Task<(int totalCount, List<SiparisTalepTeklifListDTO> datas)> GetIrsaliyeKontrolsAsync(int page, int size, bool isDasboard, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateOrUpdateAsync(SiparisTalepTeklif model,bool isDurum, CancellationToken cancellationToken);
        Task<SiparisTalepTeklif> GetByIrsaliyeNoAsync(string irsaliyeNo, long talepTeklifId, CancellationToken cancellationToken);
    }
}
