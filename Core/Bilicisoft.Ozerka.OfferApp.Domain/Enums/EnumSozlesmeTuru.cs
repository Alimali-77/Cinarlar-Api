using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumSozlesmeTuru : byte
    {
        [Display(Name = "Anahtar Teslim Götürü Bedel")]
        AnahtarTeslimGoturuBedel = 0,

        [Display(Name = "Birim Fiyatlı")]
        BirimFiyatli = 1,

        [Display(Name = "Karma")]
        Karma = 2
    }
}
