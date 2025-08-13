using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITalepTeklifService
    {
        Task<(int vade, string odemeSekli)> GetTalepTeklifByVadeAndOdemeSekli(long id);
        Task<TedarikciSingleDashboardVM> GetInfoDashboardByTedarikciIdAsync(long tedarikciId);
        Task<(int totalCount, List<TalepTeklifsByTedarikciVM> datas)> GetTalepTeklifDokumansByTedarikciIdAsync(int page, int size, long tedarikciId, CancellationToken cancellationToken);
        Task<List<TalepTeklifByTedarikciVM>> GetTalepTeklifsByTedarikciIdAsync(long tedarikciId, CancellationToken cancellationToken);
        Task<TalepTeklifSelectResultVM> SelectTalepTeklifTedarikciByIdAsync(long id, CancellationToken cancellationToken);
        Task<List<TalepTekliByIdfDokumansListVM>> GetTalepTeklifDokumansByTalepTeklifIdAsync(long talepTeklifId, long siparisId, bool isFatura, CancellationToken cancellationToken);
        Task<bool> UploadTalepTeklifDokumanByTalepTeklifAsync(long talepTeklifId, TalepTeklifDokuman model);
        Task<TalepTeklifSantiyeKontrolVM> GetTalepTeklifDetayByIdAsync(long id, CancellationToken cancellationToken);
        Task<TalepTeklifCheckVM> GetTalepTeklifByTalepTeklifNoAsync(string talepTeklifNo);
        Task<TalepTeklifSelectResultVM> SelectTalepTeklifByIdAsync(long id, List<string> aciklamas, CancellationToken cancellationToken);
        Task<TalepTeklifSelectVM> GetSelectTeklifsTedarikcisByTalepIdAsync(long talepId, CancellationToken cancellationToken);
        Task<List<TalepTeklifKarsilastirmaDetayVM>> GetTalepTeklifMalzemeDetayByIdAsync(long talepTeklifId, long talepMalzemeId, CancellationToken cancellationToken);
        Task<TalepTeklifKarsilastirmaVM> GetKarsilastirmaTabloByTalepIdAsync(long talepId, CancellationToken cancellationToken);
        Task<(int totalCount, List<TalepTeklifListVM> datas)> GetTalepTeklifsFilterAsync(int page, int size, long talepId, long tedarikciId, bool isSelect, long santiyeId, long depoId, CancellationToken cancellationToken);
        Task<(bool result, string talepTeklifNo)> CreateTalepTeklifByTedarikciAsync(string no, TalepTeklifCreateModel model, TalepTeklifDokuman talepTeklifDokuman, CancellationToken cancellationToken);
    }
}
