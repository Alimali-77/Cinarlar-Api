using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumProjeDokumanTuru : byte
    {
        [Display(Name = "İhale")]
        Ihale = 0,

        [Display(Name = "Şartname ve Projeler")]
        SartnameVeProjeler = 1,

        [Display(Name = "Keşif")]
        Kesif = 2,

        [Display(Name = "Sözleşme")]
        Sozlesme = 3,

        [Display(Name = "Yer Teslim")]
        YerTeslim = 4,

        [Display(Name = "İş Programı")]
        IsProgrami = 5,

        [Display(Name = "Hakediş")]
        Hakedis = 6,

        [Display(Name = "Genel İş Takibi")]
        GenelIsTakibi = 7,

        [Display(Name = "Raporlar")]
        Raporlar = 8,

        [Display(Name = "Gelen Yazı")]
        GelenYazi = 9,

        [Display(Name = "Giden Yazı")]
        GidenYazi = 10,

        [Display(Name = "Taşeronlar")]
        Taseronlar = 11,

        [Display(Name = "Diğer")]
        Diger = 12
    }
}
