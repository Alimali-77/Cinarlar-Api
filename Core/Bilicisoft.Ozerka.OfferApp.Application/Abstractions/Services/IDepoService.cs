using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Depos;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IDepoService
    {
        Task<List<DepoDropdownVM>> GetDeposBySirkets(List<long> sirkets, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Depo model, List<long> sirkets, CancellationToken cancellationToken);
        Task<Depo> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(int totalCount, List<Depo> datas)> GetFilterAsync(int page, int size, string? query, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Depo model, List<long> sirkets, CancellationToken cancellationToken);
    }
}
