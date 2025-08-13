using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumTeminatTuru : byte
    {
        [Display(Name = "Teminat Mektubu")]
        TeminatMektubu = 0,

        [Display(Name = "Nakit")]
        Nakit = 1,

        [Display(Name = "Devlet Tahvili")]
        DevletTahvili = 2,

        [Display(Name = "Yok")]
        Yok = 3
    }
}
