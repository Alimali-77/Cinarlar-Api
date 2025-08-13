
// File: Bilicisoft.Ozerka.OfferApp.Application/DTOs/Sirkets/SirketDTOs.cs - Updated with Tedarikci relationships
using Microsoft.AspNetCore.Http;
namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sirkets
{
    // Brief supplier info for company relationships
    public class TedarikciBriefVM
    {
        public long TedarikciId { get; set; }
        public string TedarikciAd { get; set; }
        public bool IsPrimary { get; set; }
    }

    // For creating a new record (with optional file upload)
    public class SirketCreateModel
    {
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string KisAd { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string VergiNo { get; set; }
        public string VergiDaire { get; set; }
        public string MersisNo { get; set; }
        public IFormFile? Logo { get; set; }
        // New: Initial Tedarikci associations (optional)
        public List<long>? TedarikciIds { get; set; }
    }

    // For updating an existing record (with optional file upload)
    public class SirketUpdateModel
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string KisAd { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string VergiNo { get; set; }
        public string VergiDaire { get; set; }
        public string MersisNo { get; set; }
        public IFormFile? Logo { get; set; }
    }

    // For simple dropdown listing
    public class SirketListDropdownVM
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public string? VergiNo { get; set; }
        public string? VergiDaire { get; set; }
        public string? Adres { get; set; }
    }

    // For normal list outputs
    public class SirketListVM
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string KisAd { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string VergiNo { get; set; }
        public string VergiDaire { get; set; }
        public string MersisNo { get; set; }
        public string? LogoUrl { get; set; }
        // New: Count of associated suppliers
        public int TedarikciCount { get; set; }
    }

    // For detail view
    public class SirketDetailVM
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string KisAd { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string VergiNo { get; set; }
        public string VergiDaire { get; set; }
        public string MersisNo { get; set; }
        public string? LogoUrl { get; set; }
        // New: Associated Tedarikci list
        public List<TedarikciBriefVM> AssociatedTedarikcis { get; set; } = new List<TedarikciBriefVM>();
    }
}