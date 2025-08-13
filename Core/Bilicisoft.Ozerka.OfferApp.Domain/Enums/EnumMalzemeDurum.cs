using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumMalzemeDurum : byte
    {
        [Display(Name = "Bekliyor")]
        Bekliyor = 0,
        [Display(Name = "Satın Alma Uzmanına Atandı")]
        Atandi = 1,
        [Display(Name = "Onay")]
        Onay = 2,
        [Display(Name = "Red")]
        Red = 3
    }
}
