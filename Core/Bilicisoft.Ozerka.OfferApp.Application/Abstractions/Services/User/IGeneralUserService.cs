using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services.User
{
    public interface IGeneralUserService
    {
        Task<bool> UpdateAsync(UserUpdateModel model);
        Task<bool> ChangePasswordAsync(UserPasswordChangeModel model);
        Task<(bool result, long id)> CreateAsync(UserCreateModel model);
        //Task<CreateUserResponse> CreateAsync(CreateUser model);
        //Task UpdateRefreshToken(UpdateRefreshToken user, string refreshToken, DateTime accessTokenDate, int addOnAccessTokenDate);
    }
}
