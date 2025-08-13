using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Claims;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Roles;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IRoleService
    {
        Task<RoleSingleVM> GetByIdAsync(long id);
        Task<(int totalCount, List<Role> datas)> GetFilterAsync(int page, int size);
        Task<(bool result, long id)> CreateAsync(RoleCreateModel model, List<CLaimCreateOrUpdateModel> claims, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(RoleUpdateModel model, List<CLaimCreateOrUpdateModel> claims, CancellationToken cancellationToken);
    }
}
