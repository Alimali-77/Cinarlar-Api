
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumProjeDurum : byte
    {
        [Display(Name = "Taslak")]
        Taslak = 0,

        [Display(Name = "Onay Bekliyor")]
        OnayBekliyor = 1,

        [Display(Name = "Birim Müdürü Onayı Bekliyor")]
        BirimMuduruOnayBekliyor = 2,

        [Display(Name = "Üst Yönetim Onayı Bekliyor")]
        UstYonetimOnayBekliyor = 3,

        [Display(Name = "Onaylandı")]
        Onaylandi = 4,

        [Display(Name = "Reddedildi")]
        Reddedildi = 5,

        [Display(Name = "Tamamlandı")]
        Tamamlandi = 6,

        [Display(Name = "İptal Edildi")]
        IptalEdildi = 7
    }
}
