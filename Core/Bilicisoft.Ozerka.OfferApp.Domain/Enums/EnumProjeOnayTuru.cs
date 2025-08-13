
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumProjeOnayTuru : byte
    {
        [Display(Name = "İlgili Birim Müdürü")]
        BirimMuduru = 0,

        [Display(Name = "Üst Yönetim")]
        UstYonetim = 1
    }
}
