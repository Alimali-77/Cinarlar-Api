using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumDovizTuru : byte
    {
        [Display(Name = "TRY")]
        TRY = 0,

        [Display(Name = "USD")]
        USD = 1,

        [Display(Name = "EUR")]
        EUR = 2,

        [Display(Name = "GBP")]
        GBP = 3
    }
}