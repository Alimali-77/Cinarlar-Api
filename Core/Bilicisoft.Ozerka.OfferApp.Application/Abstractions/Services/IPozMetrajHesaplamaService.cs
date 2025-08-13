// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Abstractions\Services\IPozMetrajHesaplamaService.cs
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajHesaplamas;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IPozMetrajHesaplamaService
    {
        Task<List<PozMetrajHesaplamaVM>> GetByPozMetrajIdAsync(long pozMetrajId, CancellationToken cancellationToken);
        Task<PozMetrajHesaplamaVM> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(PozMetrajHesaplamaCreateModel model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(PozMetrajHesaplamaUpdateModel model, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
        Task<bool> BulkSaveAsync(long pozMetrajId, List<PozMetrajHesaplamaCreateModel> hesaplamalar, CancellationToken cancellationToken);
        Task<decimal> CalculateTotalMiktarAsync(long pozMetrajId, CancellationToken cancellationToken);
        Task<bool> UpdatePozMetrajMiktarAsync(long pozMetrajId, CancellationToken cancellationToken);
        Task<bool> DeleteByPozMetrajIdAsync(long pozMetrajId, CancellationToken cancellationToken);
        Task<bool> ReorderAsync(long pozMetrajId, List<long> orderedIds, CancellationToken cancellationToken);
    }
}