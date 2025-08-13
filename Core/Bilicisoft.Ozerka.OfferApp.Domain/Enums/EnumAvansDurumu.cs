using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumAvansDurumu : byte
    {
        [Display(Name = "Var")]
        Var = 0,

        [Display(Name = "Yok")]
        Yok = 1
    }
}
