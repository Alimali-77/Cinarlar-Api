using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Stoks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITalepGiderService
    {
        Task<List<TalepTeklifKarsilastirmaTalepGiderVM>> GetTalepGidersByTalepIdAsync(long talepId);
        Task<(int totalCount, List<TalepGider> datas)> GetFilterByTalepIdAsync(int page, int size, long talepId, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateOrUpdateAsync(TalepGider model, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
    }
}
