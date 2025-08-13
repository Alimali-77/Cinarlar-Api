using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumVade : byte
    {
        [Display(Name = "2 Ay")]
        Iki = 3,
        [Display(Name = "6 Ay")]
        Alti = 2,
        [Display(Name = "12 Ay")]
        OnIki = 1
    }
}
