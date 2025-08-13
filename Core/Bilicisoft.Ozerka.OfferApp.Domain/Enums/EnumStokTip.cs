using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumStokTip : byte
    {
        [Display(Name = "Sarf")]
        Sarf = 1,
        [Display(Name = "Demirbaş")]
        Demirbas = 2
    }
}
