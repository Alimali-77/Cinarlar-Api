using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ISantiyeService
    {
        Task<List<SantiyeListDropdownVM>> GetSantiyesBySefAsync(bool all, CancellationToken cancellationToken);
        Task<(int totalCount, List<Santiye> datas)> GetFilterAsync(int page, int size, string? query, CancellationToken cancellationToken);
        Task<SantiyeSingleVM> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Santiye model, List<long> sirkets, List<long> idares, List<long> users, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Santiye model, List<long> sirkets, List<long> idares, List<long> users, CancellationToken cancellationToken);
        Task<List<long>> GetSantiyeSirketsBySantiyeIdAsync(long santiyesId);

        // New method to get Şantiyes by Şirket ID
        Task<List<SantiyeListDropdownVM>> GetSantiyesBySirketIdAsync(long sirketId, CancellationToken cancellationToken);
    }
}