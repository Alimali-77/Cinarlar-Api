using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services.Authentication;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Token;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services;

public class AuthService : IAuthService
{
    private readonly ITokenHandler _tokenHandler;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;

    public AuthService(
        ITokenHandler tokenHandler,
        UserManager<User> userManager,
        RoleManager<Role> roleManager
        )
    {
        _tokenHandler = tokenHandler;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    /// <summary>
    /// Kullanıcı login metodudur.
    /// </summary>
    /// <param name="userNameOrEmail"></param>
    /// <param name="password"></param>
    /// <param name="accessTokenLifeTime"></param>
    /// <returns></returns>
    /// <exception cref="BaseException"></exception>
    public async Task<Token> LoginAsync(string userNameOrEmail, string password, int accessTokenLifeTime)
    {
        User? user = await _userManager.FindByEmailAsync(userNameOrEmail); // Email
        if (user == null)
            throw new BaseException(StatusCodes.Status500InternalServerError, "Kullanıcı adı veya şifre hatalıdır.");
        if (user.Durum != Domain.Enums.CommonStatus.Active)
            throw new BaseException(StatusCodes.Status500InternalServerError, "Kullanıcı aktif değildir.");
        bool loginResult = await _userManager.CheckPasswordAsync(user, password);
        if (!loginResult)
            throw new BaseException(StatusCodes.Status500InternalServerError, "Kullanıcı adı veya şifre hatalıdır.");
        // ToDo - Claimler ve Auth burada alınabilir.
        var userRoles = await _userManager.GetRolesAsync(user);
        // Token
        Token? token = _tokenHandler.CreateAccessToken(accessTokenLifeTime, "User", user.Id.ToString(), user.UserName, user.UserName); // ToDo
        user.RefreshToken = token.RefreshToken;
        user.RefreshTokenExpireDate = token.Expiration;
        user.LastLoginDate = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        // User bilgileri TOKEN model içerisine burada eklenebilir.
        IList<System.Security.Claims.Claim> _roleClaims = new List<System.Security.Claims.Claim>();
        IList<System.Security.Claims.Claim> _userClaims = new List<System.Security.Claims.Claim>();
        Role? _role = new();
        var _roleName = userRoles.FirstOrDefault();
        if (_roleName != null)
        {
            _role = await _roleManager.Roles.Where(x => x.Name == _roleName).FirstOrDefaultAsync();
            _roleClaims = await _roleManager.GetClaimsAsync(_role);
            _userClaims = await _userManager.GetClaimsAsync(user);
        }
        var _claims = _roleClaims.Concat(_userClaims).ToList();
        token.User = new()
        {
            Id = user.Id,
            RoleName = _role != null ? _role.Ad : "-",
            Email = user.Email,
            NameSurname = user.AdSoyad,
            IsGm = userRoles.Any(a => a == "SatinAlmaMudur") ? true : false,
            IsUstYonetici = userRoles.Any(a => a == "UstYonetici") ? true : false,
            IsDepoSorumlu = userRoles.Any(a => a == "DepoSorumlu") ? true : false,
            IsKullanici = userRoles.Any(a => a == "Kullanici") ? true : false,
            IsSantiyeSef = userRoles.Any(a => a == "SantiyeSef") ? true : false,
            IsUzman = userRoles.Any(a => a == "SatinAlmaUzman") ? true : false,
            IsSistemAnalist = userRoles.Any(a => a == "SistemAnalisti") ? true : false,
            IsFinans = userRoles.Any(a => a == "Finans") ? true : false,
            IsHukuk = userRoles.Any(a => a == "Hukuk") ? true : false,
            IsMuhasebe = userRoles.Any(a => a == "Muhasebe") ? true : false,
            IsAdmin = userRoles.Any(a => a == "Admin") ? true : false,
            IsTeknikOfisUzmani = userRoles.Any(a => a == "TeknikOfisUzmani") ? true : false,
            IsTeknikOfisMuduru = userRoles.Any(a => a == "TeknikOfisMuduru") ? true : false,
            Claims = _claims.Select(s => Convert.ToInt32(s.Value)).ToList()
        };
        return token;
    }

    /// <summary>
    /// Kullanıcı refresh token ile login metodudur.
    /// </summary>
    /// <param name="refreshToken"></param>
    /// <returns></returns>
    /// <exception cref="BaseException"></exception>
    public async Task<Token> RefreshTokenLoginAsync(string refreshToken)
    {
        User? user = await _userManager.Users.Where(x => x.RefreshToken == refreshToken).FirstOrDefaultAsync();
        if (user == null)
            throw new BaseException(StatusCodes.Status401Unauthorized, "Sisteme giriş süreniz doldu, lütfen tekrar giriş yapınız.");
        if (user.Durum != Domain.Enums.CommonStatus.Active)
            throw new BaseException(StatusCodes.Status500InternalServerError, "Kullanıcı aktif değildir.");
        Token? token = _tokenHandler.CreateAccessToken(12000, "User", user.Id.ToString(), user.UserName, user.UserName); // ToDo
        user.RefreshToken = token.RefreshToken;
        user.RefreshTokenExpireDate = token.Expiration;
        user.LastLoginDate = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        // ToDo - Claimler ve Auth burada alınabilir.
        var userRoles = await _userManager.GetRolesAsync(user);
        // User bilgileri TOKEN model içerisine burada eklenebilir.
        IList<System.Security.Claims.Claim> _roleClaims = new List<System.Security.Claims.Claim>();
        IList<System.Security.Claims.Claim> _userClaims = new List<System.Security.Claims.Claim>();
        Role? _role = new();
        var _roleName = userRoles.FirstOrDefault();
        if (_roleName != null)
        {
            _role = await _roleManager.Roles.Where(x => x.Name == _roleName).FirstOrDefaultAsync();
            _roleClaims = await _roleManager.GetClaimsAsync(_role);
            _userClaims = await _userManager.GetClaimsAsync(user);
        }
        var _claims = _roleClaims.Concat(_userClaims).ToList();
        token.User = new()
        {
            Id = user.Id,
            RoleName = _role != null ? _role.Ad : "-",
            Email = user.Email,
            NameSurname = user.AdSoyad,
            IsGm = userRoles.Any(a => a == "SatinAlmaMudur") ? true : false,
            IsUstYonetici = userRoles.Any(a => a == "UstYonetici") ? true : false,
            IsDepoSorumlu = userRoles.Any(a => a == "DepoSorumlu") ? true : false,
            IsKullanici = userRoles.Any(a => a == "Kullanici") ? true : false,
            IsSantiyeSef = userRoles.Any(a => a == "SantiyeSef") ? true : false,
            IsUzman = userRoles.Any(a => a == "SatinAlmaUzman") ? true : false,
            IsSistemAnalist = userRoles.Any(a => a == "SistemAnalisti") ? true : false,
            IsFinans = userRoles.Any(a => a == "Finans") ? true : false,
            IsHukuk = userRoles.Any(a => a == "Hukuk") ? true : false,
            IsMuhasebe = userRoles.Any(a => a == "Muhasebe") ? true : false,
            IsAdmin = userRoles.Any(a => a == "Admin") ? true : false,
            IsTeknikOfisUzmani = userRoles.Any(a => a == "TeknikOfisUzmani") ? true : false,
            IsTeknikOfisMuduru = userRoles.Any(a => a == "TeknikOfisMuduru") ? true : false,
            Claims = _claims.Select(s => Convert.ToInt32(s.Value)).ToList()
        };
        return token;
    }

    /// <summary>
    /// Google login implementation
    /// </summary>
    /// <param name="idToken"></param>
    /// <param name="provider"></param>
    /// <param name="accessTokenLifeTime"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public async Task<Token> GoogleLoginAsync(string idToken, string provider, int accessTokenLifeTime)
    {
        // Implement Google login logic or throw NotImplementedException for now
        throw new NotImplementedException("Google login not implemented yet");
    }

    /// <summary>
    /// Refresh token user login - delegates to RefreshTokenLoginAsync
    /// </summary>
    /// <param name="refreshToken"></param>
    /// <returns></returns>
    public async Task<Token> RefreshTokenUserLoginAsync(string refreshToken)
    {
        return await RefreshTokenLoginAsync(refreshToken);
    }
}