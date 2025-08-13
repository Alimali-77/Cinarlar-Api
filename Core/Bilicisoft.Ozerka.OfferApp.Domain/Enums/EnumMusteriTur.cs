using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumMusteriTur : byte
    {
        [Display(Name = "Kamu")]
        Kamu = 0,

        [Display(Name = "Kamu İştiraki")]
        KamuIstiraki = 1,

        [Display(Name = "Vakıf")]
        Vakif = 2,

        [Display(Name = "Yurt Dışı")]
        YurtDisi = 3,

        [Display(Name = "Özel Sektör")]
        OzelSektor = 4
    }
}
