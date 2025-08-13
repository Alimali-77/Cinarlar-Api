using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumParaBirim : byte
    {
        [Display(Name = "₺")]
        TL = 1,
        [Display(Name = "$")]
        USD = 2,
        [Display(Name = "€")]
        EUR = 3
    }
}
