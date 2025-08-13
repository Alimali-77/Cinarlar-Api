using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITedarikciKategoriService
    {
        Task<bool> CreateOrUpdateAsync(long id, List<long> selectedkategoris, List<long> deletedkategoris, CancellationToken cancellationToken);
        Task<KategoriDropdownVM> ListCheckedAsync(long ustKategoriId, long tedarikciId, CancellationToken cancellationToken);
    }
}
