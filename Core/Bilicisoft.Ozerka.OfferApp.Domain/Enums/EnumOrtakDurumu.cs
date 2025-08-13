using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumOrtakDurumu : byte
    {
        [Display(Name = "Yok")]
        Yok = 0,

        [Display(Name = "Var")]
        Var = 1
    }
}