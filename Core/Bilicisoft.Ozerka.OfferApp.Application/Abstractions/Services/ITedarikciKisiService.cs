using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITedarikciKisiService
    {
        Task<bool> DeleteAsync(long id);
        Task<(bool result, long id)> CreateAsync(TedarikciKisi model, CancellationToken cancellationToken);
        Task<(int totalCount, List<TedarikciKisi> datas)> GetFilterAsync(int page, int size, long tedarikciId, string? query, CancellationToken cancellationToken);
    }
}
