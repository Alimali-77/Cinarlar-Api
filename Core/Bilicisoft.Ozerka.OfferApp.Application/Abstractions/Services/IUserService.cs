using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services.User;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IUserService : IGeneralUserService
    {
        Task<bool> DeleteAsync(long id);
        Task<UserTalepSingleVM> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(int totalCount, List<UserTalepListVM> datas)> GetUsersByTalepAsync(int page, int size, bool isSatis, CancellationToken cancellationToken);
        Task<List<UserListVM>> Gets(EnumRol enumRol, CancellationToken cancellationToken);
    }
}
