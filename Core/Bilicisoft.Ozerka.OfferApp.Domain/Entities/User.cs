using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities;

public class User : IdentityUser<long>
{
    public string AdSoyad { get; set; } = "";
    public string? Unvan { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpireDate { get; set; }
    public CommonStatus Durum { get; set; }
    public ICollection<Depo>? Depos { get; set; }
    public ICollection<Santiye>? Santiyes { get; set; }
    public ICollection<TalepUser>? TalepUsers { get; set; }
    public ICollection<TalepMalzeme>? TalepMalzemes { get; set; }
    public ICollection<UserSantiye> UserSantiyes { get; set; }
    public ICollection<UserNot> UserNots { get; set; }
    // public ICollection<IdentityUserRole<long>>? UserRoles { get; set; }
    //public ICollection<IdentityUserRole<long>> UserRoles { get; set; }
}
