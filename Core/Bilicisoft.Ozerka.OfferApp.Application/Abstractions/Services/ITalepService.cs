using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Dashboards;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITalepService
    {
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
        Task SetAnaTalepDurumControlAsync(long talepId, long currentTalepId);
        Task<List<long>> GetTalepTeklifsTalepIdsAsync(long _userId);
        Task<TalepDashboardVM> GetDashboardAsync();
        Task<(int totalCount, List<TalepsByTalepIdVM> datas)> GetTalepKontrolListAsync(int page, int size, CancellationToken cancellationToken);
        Task<(int totalCount, List<TalepsByTalepIdVM> datas)> GetTalepsByTalepIdAsync(int page, int size, long id, CancellationToken cancellationToken);
        Task<bool> CheckTalepAsync(long talepId, EnumTalepDurum enumTalepDurum, string? aciklama, CancellationToken cancellationToken);
        Task<TalepTeklifSingleVM> GetTalepTeklifByTedarikciGuidAndTalepGuidAsync(string talepGuid, string tedarikciGuid, CancellationToken cancellationToken);
        Task<(bool result, List<TalepTeklifTedarikciVM> datas, string talepAd)> CreateTalepTedarikcisAsync(long talepId, List<TalepTedarikciListVM> tedarikcis, bool isTeklifEkle, string aciklama, CancellationToken cancellationToken);
        Task<TalepFilterSingleVM> GetFilterByIdAsync(long id, CancellationToken cancellationToken);
        Task<(int totalCount, List<TalepFilterListVM> datas)> GetFilterAsync(int page, int size, string? query, bool isTeklif, TalepsSearchModel searchModel, CancellationToken cancellationToken);
        Task<TalepSingleVM> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Talep model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(long id, TalepTeklifUpdateModel model, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Talep model, CancellationToken cancellationToken);
    }
}
