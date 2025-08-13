using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumSozlesmeDokumanTuru : byte
    {
        [Display(Name = "Sözleşme Metni")]
        SozlesmeMetni = 0,

        [Display(Name = "Teminat Mektubu")]
        TeminatMektubu = 1,

        [Display(Name = "Yer Teslim Tutanağı")]
        YerTeslimTutanagi = 2,

        [Display(Name = "Avans Teminatı")]
        AvansTeminati = 3,

        [Display(Name = "İş Programı")]
        IsProgrami = 4,

        [Display(Name = "Zeyilname")]
        Zeyilname = 5,

        [Display(Name = "Diğer")]
        Diger = 6
    }
}
