using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepDokumans;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITalepDokumanService
    {
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
        Task<List<TalepDokumanByTalepListDTO>> GetTalepDokumansByTalepIdAsync(long talepId, long? ustTalepId, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(TalepDokuman model, CancellationToken cancellationToken);
    }
}
