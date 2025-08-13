namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services.Authentication
{
    public interface IExternalAuthentication
    {
        Task<DTOs.Token> GoogleLoginAsync(string idToken, string provider, int accessTokenLifeTime);
        Task<DTOs.Token> RefreshTokenUserLoginAsync(string refreshToken);
    }
}
