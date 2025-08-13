using Microsoft.AspNetCore.Identity;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities;

public class Role : IdentityRole<long>
{
    public string? Ad { get; set; }
}
