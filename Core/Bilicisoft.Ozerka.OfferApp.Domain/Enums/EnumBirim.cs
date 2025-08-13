using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumBirim
    {
        [Display(Name = "cm")]
        cm = 1,
        [Display(Name = "mm")]
        mm = 2,
        [Display(Name = "lt")]
        lt = 3,
        [Display(Name = "ton")]
        ton = 4,
        [Display(Name = "kg")]
        kg = 5,
        [Display(Name = "adet")]
        adet = 6,
        [Display(Name = "varil")]
        varil = 7,
        [Display(Name = "tüp")]
        tup = 8,
        [Display(Name = "koli")]
        koli = 9,
        [Display(Name = "metre")]
        metre = 10,
        [Display(Name = "trb")]
        trb = 11,
        [Display(Name = "paket")]
        paket = 12,
        [Display(Name = "tnk")]
        tnk = 13,
        [Display(Name = "plk")]
        plk = 14,
        [Display(Name = "gln")]
        gln = 15,
        [Display(Name = "bdn")]
        bdn = 16,
        [Display(Name = "pkt")]
        pkt = 17,
        [Display(Name = "yok")]
        yok = 18,
        [Display(Name = "m2")]
        m2 = 19,
        [Display(Name = "m3")]
        m3 = 20,
        [Display(Name = "torba")]
        torba = 21,
        [Display(Name = "set")]
        set = 22,
        [Display(Name = "kova")]
        kova = 23,
        [Display(Name = "rulo")]
        rulo = 24,
        [Display(Name = "hizmet")]
        hizmet = 25,
        [Display(Name = "takım")]
        takim = 26,
        [Display(Name = "kutu")]
        kutu = 27
    }
}