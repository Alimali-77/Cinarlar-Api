using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITalepMalzemeService
    {
        Task<List<TalepMalzeme>> GetTalepMalzemesByIdAsync(long talepId, CancellationToken cancellationToken);
        Task<List<long>> GetTalepKategorisByTalepIdAsync(long talepId, CancellationToken cancellationToken);
        Task<(int totalCount, List<TalepMalzemeListVM> datas)> GetTalepMalzemesByTalepIdAsync(int page, int size, long talepId, bool isAll, bool isTeklif, CancellationToken cancellationToken);
        Task<bool> AssignTalepMalzemesAsync(long talepId, bool isAssign, List<long> talepMalzemeIds, long userId, CancellationToken cancellationToken);
        Task<(int totalCount, List<TalepMalzeme> datas)> GetFilterAsync(int page, int size, int talepId, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(TalepMalzeme model, string textMiktar, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(TalepMalzeme model, string textMiktar, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
    }
}
