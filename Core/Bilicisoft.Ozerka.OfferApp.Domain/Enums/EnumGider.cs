using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumGider : byte
    {
        [Display(Name = "Nakliye")]
        Nakliye = 1,
        [Display(Name = "Diğer")]
        Diger = 2
    }
}
