using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumGiderTuru : byte
    {
        [Display(Name = "İdari Gider")]
        IdariGider = 0,

        [Display(Name = "Şantiye Genel Gideri")]
        SantiyeGenelGideri = 1,

        [Display(Name = "Personel Gideri")]
        PersonelGideri = 2,

        [Display(Name = "Araç Gideri")]
        AracGideri = 3,

        [Display(Name = "Diğer")]
        Diger = 4
    }
}