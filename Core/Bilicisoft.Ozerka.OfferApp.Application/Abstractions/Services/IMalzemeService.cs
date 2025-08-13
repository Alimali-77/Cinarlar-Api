using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IMalzemeService
    {
        Task<(int totalCount, List<Malzeme> datas)> GetFilterByKategoriAsync(int page, int size, long kategoriId, long? sirketId = null, bool? hasSirket = null, CancellationToken cancellationToken = default);
        Task<(Malzeme malzeme, long ustKategoriId)> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(int totalCount, List<Malzeme> datas)> GetFilterAsync(int page, int size, string? query, bool isFavori, bool isHizmet, long? sirketId = null, bool? hasSirket = null, CancellationToken cancellationToken = default);
        Task<(int totalCount, List<Malzeme> datas)> GetFilterBySirketAsync(int page, int size, long sirketId, CancellationToken cancellationToken = default);
        Task<(bool result, long id)> CreateAsync(Malzeme model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Malzeme model, CancellationToken cancellationToken);
    }
}