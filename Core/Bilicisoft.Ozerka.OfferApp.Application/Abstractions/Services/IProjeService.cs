using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IProjeService
    {
        Task<(int totalCount, List<Proje> datas)> GetFilterAsync(int page, int size, string query, long? musteriId, long? sirketId, string ulke, string il, EnumProjeDurum? durum, CancellationToken cancellationToken);
        Task<Proje> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Proje model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Proje model, CancellationToken cancellationToken);
        Task<bool> SendToApprovalAsync(long projeId, string aciklama, CancellationToken cancellationToken);
        Task<bool> ApproveProjeAsync(long projeId, long onaylayanId, EnumProjeOnayTuru onayTuru, string aciklama, bool isApproved, CancellationToken cancellationToken);
        Task<List<ProjeOnay>> GetProjeOnaysAsync(long projeId, CancellationToken cancellationToken);
        Task<List<ProjeYetkiliKisi>> GetProjeYetkiliKisisAsync(long projeId, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateProjeYetkiliKisiAsync(ProjeYetkiliKisi model, CancellationToken cancellationToken);
        Task<bool> UpdateProjeYetkiliKisiAsync(ProjeYetkiliKisi model, CancellationToken cancellationToken);
        Task<bool> DeleteProjeYetkiliKisiAsync(long id, CancellationToken cancellationToken);
        Task<List<ProjeApprovalPendingVM>> GetProjeApprovalPendingAsync(long userId, EnumProjeOnayTuru onayTuru, CancellationToken cancellationToken);
    }
}