// File: Bilicisoft.Ozerka.OfferApp.Domain/Entities/Tedarikci.cs
using System;
using System.Collections.Generic;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Tedarikci : BaseEntity
    {
        public string TedarikciGuid { get; set; }
            = $"{Guid.NewGuid()}-{Guid.NewGuid()}";
        public string Unvan { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
            = Guid.NewGuid().ToString().Substring(0, 6);
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public string MerkezIl { get; set; }
        public string? VergiDaire { get; set; }
        public string? VergiNumara { get; set; }
        public string? Aciklama { get; set; }
        public string? Iban { get; set; }

        // Relations
        public ICollection<TedarikciDokuman> TedarikciDokumans { get; set; }
        public ICollection<TedarikciKategori> TedarikciKategoris { get; set; }
        public ICollection<TedarikciSube> TedarikciSubes { get; set; }
        public ICollection<TedarikciKisi> TedarikciKisis { get; set; }
        public ICollection<TalepTedarikci> TalepTedarikcis { get; set; }
        public ICollection<TalepTeklif>? TalepTeklifs { get; set; }

        // New: Many-to-many relationship with Sirket
        public ICollection<SirketTedarikci>? SirketTedarikcis { get; set; }

        // NEW: Navigation property for AltYukleniciSozlesmes
        public ICollection<AltYukleniciSozlesme>? AltYukleniciSozlesmes { get; set; }
    }
}