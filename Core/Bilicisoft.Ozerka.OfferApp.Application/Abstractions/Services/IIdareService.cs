using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Idares;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IIdareService
    {
        Task<Idare> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(int totalCount, List<Idare> datas)> GetFilterAsync(int page, int size, string? query, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Idare model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Idare model, CancellationToken cancellationToken);
        Task<List<IdareListVM>> GetsIdareDropdownAsync(CancellationToken cancellationToken);
    }
}
