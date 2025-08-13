using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumKdv : byte
    {
        [Display(Name = "0")]
        Kdv0 = 1,
        [Display(Name = "1")]
        Kdv1 = 2,
        [Display(Name = "10")]
        Kdv10 = 3,
        [Display(Name = "20")]
        Kdv20 = 4
    }
}
