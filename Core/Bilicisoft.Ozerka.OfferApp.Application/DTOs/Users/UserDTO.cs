using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;

public class UserListVM
{
    public long Id { get; set; }
    public string AdSoyad { get; set; }
}

public class UserTalepListVM
{
    public long Id { get; set; }
    public string AdSoyad { get; set; }
    public string? Unvan { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public CommonStatus Durum { get; set; }
}

public class UserTalepSingleVM
{
    public long Id { get; set; }
    public string AdSoyad { get; set; }
    public string? Unvan { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public CommonStatus Durum { get; set; }
}

public class UserCreateModel
{
    public string AdSoyad { get; set; }
    public string Unvan { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public List<string> Roles { get; set; } = new List<string>();
}

public class UserUpdateModel
{
    public string? Password { get; set; }
    public long Id { get; set; }
    public string AdSoyad { get; set; }
    public string Unvan { get; set; }
    public string PhoneNumber { get; set; }
    public CommonStatus Durum { get; set; }
    public List<string> Roles { get; set; } = new List<string>();
}

public class UserPasswordChangeModel
{
    public long Id { get; set; }
    public string CurrentPassword { get; set; }
    public string NewPassword { get; set; }
}