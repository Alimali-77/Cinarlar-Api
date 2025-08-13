using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITedarikciDokumanService
    {
        Task<List<UserListVM>> GetTedarikciDokumanByYetkilis(long id);
        Task<bool> UpdateAsync(long id, string yetkiliIds);
        Task<(bool result, long id)> CreateAsync(TedarikciDokuman model, CancellationToken cancellationToken);
        Task<(int totalCount, List<TedarikciDokumanListDTO> datas)> GetFilterAsync(int page, int size, long tedarikciId, string? query, CancellationToken cancellationToken);
    }
}
