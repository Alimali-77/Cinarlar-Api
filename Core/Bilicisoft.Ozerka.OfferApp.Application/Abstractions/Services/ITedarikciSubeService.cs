using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITedarikciSubeService
    {
        Task<bool> DeleteAsync(long id);
        Task<(bool result, long id)> CreateAsync(TedarikciSube model, CancellationToken cancellationToken);
        Task<(int totalCount, List<TedarikciSube> datas)> GetFilterAsync(int page, int size, long tedarikciId, string? query, CancellationToken cancellationToken);
    }
}
