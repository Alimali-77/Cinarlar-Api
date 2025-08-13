// src\Core\Bilicisoft.Ozerka.OfferApp.Domain\Entities\Ihale.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Ihale : BaseEntity
    {
        public long ProjeId { get; set; }
        public string IsinAdi { get; set; } = "";
        public string IhaleKayitNo { get; set; } = "";
        public DateTime IhaleTarihi { get; set; }
        public string IhaleyiYapanIdare { get; set; } = "";
        public string IsinYeri { get; set; } = "";
        public EnumSozlesmeTuru EnumSozlesmeTuru { get; set; }
        public int SozlesmeyeGoreIsinSuresi { get; set; } = 0;
        public EnumDovizTuru EnumDovizTuru { get; set; } = EnumDovizTuru.TRY;
        public decimal Kur { get; set; } = 1.0M;
        public EnumAvansDurumu EnumAvansDurumu { get; set; }
        public decimal? AvanYuzdesi { get; set; }
        public EnumFiyatFarki EnumFiyatFarki { get; set; }
        public decimal ItirazSikayetBedeli { get; set; } = 0;
        public string IsinNiteligi { get; set; } = "";
        public string CalisilmayanDonemAraligi { get; set; } = "";
        public decimal ToplamInsaatAlaniM2 { get; set; } = 0;
        public string YillikOdenekDilimleri { get; set; } = "";
        public EnumOrtakDurumu EnumOrtakDurumu { get; set; }
        public string BenzerIsGrubu { get; set; } = "";
        public decimal IsDeneyimOrani { get; set; } = 100.0M;

        public bool IsAktif { get; set; } = true;
        public string Notlar { get; set; } = "";

        // Navigation properties
        public Proje Proje { get; set; }
        public ICollection<IhaleDokuman> IhaleDokumans { get; set; } = new List<IhaleDokuman>();
    }
}