using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumSozlesmeImzaDurumu : byte
    {
        [Display(Name = "İmza Bekliyor")]
        ImzaBekliyor = 0,

        [Display(Name = "İmzalandı")]
        Imzalandi = 1
    }
}
