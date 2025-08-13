
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumProjeOnayDurumu : byte
    {
        [Display(Name = "Bekliyor")]
        Bekliyor = 0,

        [Display(Name = "Onaylandı")]
        Onaylandi = 1,

        [Display(Name = "Reddedildi")]
        Reddedildi = 2
    }
}
