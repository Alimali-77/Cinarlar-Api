using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Santiyes
{
    public class SantiyeCreateModel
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
        public List<long> Sirkets { get; set; }
        public List<long> Idares { get; set; }
        public List<long> Users { get; set; }
    }

    public class SantiyeUpdateModel
    {
        public long Id { get; set; }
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
        public List<long> Sirkets { get; set; }
        public List<long> Idares { get; set; }
        public List<long> Users { get; set; }
    }

    public class SantiyeSingleVM
    {
        public long Id { get; set; }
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
        public List<SantiyeListDropdownVM> SantiyeSirkets { get; set; }
        public List<SantiyeListDropdownVM> SantiyeIdares { get; set; }
        public List<SantiyeUserDropdownVM> SantiyeUsers { get; set; }
    }

    public class SantiyeListDropdownVM
    {
        public long Id { get; set; }
        public string Ad { get; set; }
    }

    public class SantiyeUserDropdownVM
    {
        public long Id { get; set; }
        public string AdSoyad { get; set; }
    }
}
