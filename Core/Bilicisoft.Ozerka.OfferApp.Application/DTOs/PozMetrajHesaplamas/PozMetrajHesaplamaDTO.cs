// src\Core\Bilicisoft.Ozerka.OfferApp.Application\DTOs\PozMetrajHesaplamas\PozMetrajHesaplamaVM.cs
namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajHesaplamas
{
    public class PozMetrajHesaplamaVM
    {
        public long Id { get; set; }
        public long PozMetrajId { get; set; }
        public string Aciklama { get; set; } = "";
        public decimal Adet { get; set; }
        public decimal Boy { get; set; }
        public decimal En { get; set; }
        public decimal Yukseklik { get; set; }
        public decimal Azi { get; set; }
        public bool IsMinha { get; set; }
        public int Sira { get; set; }
        public DateTime EklemeTarih { get; set; }
        public DateTime? GuncellemeTarih { get; set; }
    }

    public class PozMetrajHesaplamaCreateModel
    {
        public long PozMetrajId { get; set; }
        public string Aciklama { get; set; } = "";
        public decimal Adet { get; set; }
        public decimal Boy { get; set; }
        public decimal En { get; set; }
        public decimal Yukseklik { get; set; }
        public int Sira { get; set; }
    }

    public class PozMetrajHesaplamaUpdateModel
    {
        public long Id { get; set; }
        public long PozMetrajId { get; set; }
        public string Aciklama { get; set; } = "";
        public decimal Adet { get; set; }
        public decimal Boy { get; set; }
        public decimal En { get; set; }
        public decimal Yukseklik { get; set; }
        public int Sira { get; set; }
    }

    public class PozMetrajHesaplamaResponse
    {
        public bool IsSuccess { get; set; }
        public long Id { get; set; }
        public string ErrorMessage { get; set; } = "";
    }

    public class PozMetrajHesaplamasResponse
    {
        public List<PozMetrajHesaplamaVM> Hesaplamalar { get; set; } = new();
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; } = "";
    }

    public class BulkSavePozMetrajHesaplamaModel
    {
        public long PozMetrajId { get; set; }
        public List<PozMetrajHesaplamaCreateModel> Hesaplamalar { get; set; } = new();
    }

    public class CalculateMiktarResponse
    {
        public decimal ToplamMiktar { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; } = "";
    }
}