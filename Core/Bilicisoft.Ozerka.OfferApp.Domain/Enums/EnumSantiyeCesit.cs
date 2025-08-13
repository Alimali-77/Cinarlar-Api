using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumSantiyeCesit : byte
    {
        [Display(Name = "Kentsel Dönüşüm Şantiyesi")]
        KentselDonusum = 1,
        [Display(Name = "Diğer")]
        Diger = 2,
    }
}
