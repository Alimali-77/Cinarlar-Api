using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumIhaleDokumanTuru : byte
    {
        [Display(Name = "İhale İlanı")]
        IhaleIlani = 0,

        [Display(Name = "İdari Şartname")]
        IdariSartname = 1,

        [Display(Name = "Teknik Şartname")]
        TeknikSartname = 2,

        [Display(Name = "Zeyilname")]
        Zeyilname = 3,

        [Display(Name = "Proje")]
        Proje = 4,

        [Display(Name = "Açıklama")]
        Aciklama = 5,

        [Display(Name = "Diğer")]
        Diger = 6
    }
}
