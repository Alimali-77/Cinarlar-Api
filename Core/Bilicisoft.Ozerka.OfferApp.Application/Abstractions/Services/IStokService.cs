using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Stoks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemeDetayKontrols;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IStokService
    {
        Task<bool> StokOperationAsync(List<TalepMalzemeDetayStokKontrolListDTO> datas, long depoId); // Stok Operasyonu
        Task<List<TalepMalzemeDepoStokVM>> GetStokDetayByDepoIdAndMalzemeIdAsync(long malzemeId, long depoId, CancellationToken cancellationToken);
        Task<List<DepoMalzemeStokDetay>> GetStokByDepoIdAndMalzemeIdAsync(long malzemeId, long depoId, CancellationToken cancellationToken);
        Task<(int totalCount, List<StokDepoListVM> datas)> GetFilterByDepoIdAsync(int page, int size, long depoId, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(DepoMalzemeStok model, CancellationToken cancellationToken);
    }
}
