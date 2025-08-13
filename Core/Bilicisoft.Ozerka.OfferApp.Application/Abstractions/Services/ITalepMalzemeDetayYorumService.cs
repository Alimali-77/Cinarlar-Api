using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemeDetayYorums;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITalepMalzemeDetayYorumService
    {
        Task<List<TalepMalzemeDetayYorumControlVM>> GetTalepMalzemeDetayYorumsByTalepId(long talepId, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(TalepMalzemeDetayYorum model, CancellationToken cancellationToken);
        Task<List<TalepMalzemeDetayYorumListVM>> Gets(long id, long talepMalzemeId, CancellationToken cancellationToken);
    }
}
