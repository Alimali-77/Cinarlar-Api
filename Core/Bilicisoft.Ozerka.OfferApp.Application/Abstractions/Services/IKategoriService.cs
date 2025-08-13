using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;

public interface IKategoriService
{
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
    Task<Kategori> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task<(int totalCount, List<Kategori> kategoris)> GetsAsync(int page, int size, CancellationToken cancellationToken); // Kategori Listeleme
    Task<List<KategoriDropdownModel>> GetKategorisDropdownAsync(long ustKategoriId);
    Task<List<Kategori>> GetKategorisAsync(long ustKategoriId, bool isAll, CancellationToken cancellationToken);
    Task<(bool result, long id)> CreateAsync(Kategori model, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Kategori model, CancellationToken cancellationToken);
}
