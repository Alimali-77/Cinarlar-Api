using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Santiye : BaseEntity
    {
        public long UserId { get; set; }
        public string Ad { get; set; }
        public EnumSantiyeCesit EnumSantiyeCesit { get; set; }
        public DateTime RuhsatTarih { get; set; }
        public string RuhsatNo { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public string? Pafta { get; set; }
        public string? Ada { get; set; }
        public string? Parsel { get; set; }
        public string Adres { get; set; }
        public User User { get; set; }
        public ICollection<SantiyeSirket>? SantiyeSirkets { get; set; }
        public ICollection<SantiyeIdare>? SantiyeIdares { get; set; }
        public ICollection<Talep> Taleps { get; set; }
        public ICollection<UserSantiye>? UserSantiyes { get; set; }
    }
}
