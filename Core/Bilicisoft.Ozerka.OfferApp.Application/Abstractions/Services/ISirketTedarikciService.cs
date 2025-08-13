
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.SirketTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ISirketTedarikciService
    {
        Task<(bool result, long id)> CreateAsync(SirketTedarikci model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(SirketTedarikci model, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
        Task<SirketTedarikci?> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<List<SirketTedarikciListVM>> GetBySirketIdAsync(long sirketId, CancellationToken cancellationToken);
        Task<List<SirketTedarikciListVM>> GetByTedarikciIdAsync(long tedarikciId, CancellationToken cancellationToken);
        Task<(int totalCount, List<SirketTedarikciListVM> datas)> GetFilterAsync(int page, int size, long? sirketId, long? tedarikciId, CancellationToken cancellationToken);

        // Bulk operations
        Task<bool> CreateBulkAsync(long entityId, bool isSirket, List<long> relatedIds, CancellationToken cancellationToken);
        Task<bool> UpdateBulkAsync(long entityId, bool isSirket, List<long> relatedIds, CancellationToken cancellationToken);
        Task<bool> DeleteBySirketAndTedarikciAsync(long sirketId, long tedarikciId, CancellationToken cancellationToken);
        Task<bool> SetPrimaryRelationshipAsync(long id, CancellationToken cancellationToken);
    }
}