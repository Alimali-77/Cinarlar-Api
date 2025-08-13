using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes
{
    // DTOs for contract management
    public class SozlesmeCreateModel
    {
        [Required(ErrorMessage = "Proje seçimi zorunludur")]
        public long ProjeId { get; set; }

        [Required(ErrorMessage = "Yüklenici seçimi zorunludur")]
        public long SirketId { get; set; }

        [Required(ErrorMessage = "Sözleşme numarası zorunludur")]
        [StringLength(100, ErrorMessage = "Sözleşme numarası maksimum 100 karakter olabilir")]
        public string SozlesmeNumarasi { get; set; } = "";

        [Required(ErrorMessage = "Sözleşme konusu zorunludur")]
        [StringLength(1000, ErrorMessage = "Sözleşme konusu maksimum 1000 karakter olabilir")]
        public string SozlesmeKonusu { get; set; } = "";

        [Range(0, double.MaxValue, ErrorMessage = "Zeyilname dahil toplam bedel negatif olamaz")]
        public decimal ZeyilnameDahilToplamSozlesmeBedeli { get; set; }

        public DateTime SozlesmeTalepTarihi { get; set; }
        public DateTime SozlesmeImzaTarihi { get; set; }
        public DateTime SozlesmeBaslangicTarihi { get; set; }
        public DateTime SozlesmeBitisTarihi { get; set; }
        public EnumSozlesmeTuru EnumSozlesmeTuru { get; set; }
        public EnumSozlesmeImzaDurumu EnumSozlesmeImzaDurumu { get; set; }
        public EnumOdemeSekli EnumOdemeSekli { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Sözleşme bedeli pozitif bir değer olmalıdır")]
        public decimal SozlesmeBedeli { get; set; }

        [Range(0, 100, ErrorMessage = "Damga vergisi yüzdesi 0-100 arasında olmalıdır")]
        public decimal DamgaVergisiYuzde { get; set; }

        [Range(0, 100, ErrorMessage = "KDV tevkifatı yüzdesi 0-100 arasında olmalıdır")]
        public decimal KDVTevkifatiYuzde { get; set; }

        [Range(0, 100, ErrorMessage = "Stopaj yüzdesi 0-100 arasında olmalıdır")]
        public decimal StopajYuzde { get; set; }

        public EnumTeminatTuru EnumAvansTeminatTuru { get; set; }
        public DateTime? AvansTeminatTarihi { get; set; }
        public EnumTeminatTuru EnumKesinTeminatTuru { get; set; }
        public DateTime? KesinTeminatTarihi { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Kesin teminat tutarı negatif olamaz")]
        public decimal KesinTeminatTutari { get; set; }

        [StringLength(200, ErrorMessage = "İşveren temsilcisi adı maksimum 200 karakter olabilir")]
        public string IsverenTemsilcisi { get; set; } = "";

        [StringLength(50, ErrorMessage = "Telefon numarası maksimum 50 karakter olabilir")]
        public string IsverenTemsilcisiTelefon { get; set; } = "";

        public DateTime? YerTeslimTarihi { get; set; }

        [Range(1, 3650, ErrorMessage = "İş süresi 1-3650 gün arasında olmalıdır")]
        public int IsinSuresiGun { get; set; }

        [Range(0.0001, 1000000, ErrorMessage = "Döviz kuru geçerli bir değer olmalıdır")]
        public decimal HakedisOdemeDovizKuru { get; set; } = 1;

        [Range(0, 100, ErrorMessage = "Avans tutarı %0-100 arasında olmalıdır")]
        public decimal AvansTutariYuzde { get; set; }

        [Range(0, 100, ErrorMessage = "Avans kesintisi %0-100 arasında olmalıdır")]
        public decimal AvansKesintisiYuzde { get; set; }

        [Range(0, 100, ErrorMessage = "İhzarat miktarı %0-100 arasında olmalıdır")]
        public decimal IhzaratMiktariYuzde { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Avans teminat mektup miktarı negatif olamaz")]
        public decimal AvansTeminatMektubuMiktari { get; set; }

        [Range(0, 3650, ErrorMessage = "Avans teminat mektup süresi 0-3650 gün arasında olmalıdır")]
        public int AvansTeminatMektubuSuresiGun { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Kesin teminat mektup miktarı negatif olamaz")]
        public decimal KesinTeminatMektubuMiktari { get; set; }

        [Range(0, 3650, ErrorMessage = "Kesin teminat mektup süresi 0-3650 gün arasında olmalıdır")]
        public int KesinTeminatMektubuSuresiGun { get; set; }

        [Range(0, 100, ErrorMessage = "Nakit teminat %0-100 arasında olmalıdır")]
        public decimal NakitTeminatYuzde { get; set; }

        [Range(0, 3650, ErrorMessage = "Kesin kabul süresi 0-3650 gün arasında olmalıdır")]
        public int KesinKabulSuresiGun { get; set; }

        public EnumDovizTuru EnumDovizTuru { get; set; } = EnumDovizTuru.TRY;

        [StringLength(2000, ErrorMessage = "Notlar maksimum 2000 karakter olabilir")]
        public string Notlar { get; set; } = "";
    }

    public class SozlesmeUpdateModel : SozlesmeCreateModel
    {
        public long Id { get; set; }
        public bool IsAktif { get; set; } = true;
    }

    public class SozlesmeListVM
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public string ProjeAdi { get; set; } = "";
        public string IsverenUnvan { get; set; } = "";
        public long SirketId { get; set; }
        public string SirketAd { get; set; } = "";
        public string SozlesmeNumarasi { get; set; } = "";
        public string SozlesmeKonusu { get; set; } = "";
        public decimal SozlesmeBedeli { get; set; }
        public DateTime SozlesmeImzaTarihi { get; set; }
        public DateTime SozlesmeBaslangicTarihi { get; set; }
        public DateTime SozlesmeBitisTarihi { get; set; }
        public EnumSozlesmeTuru EnumSozlesmeTuru { get; set; }
        public string EnumSozlesmeTuruAd { get; set; } = "";
        public EnumSozlesmeImzaDurumu EnumSozlesmeImzaDurumu { get; set; }
        public string EnumSozlesmeImzaDurumuAd { get; set; } = "";
        public EnumOdemeSekli EnumOdemeSekli { get; set; }
        public string EnumOdemeSekliAd { get; set; } = "";
        public EnumDovizTuru EnumDovizTuru { get; set; }
        public string EnumDovizTuruAd { get; set; } = "";
        public bool IsAktif { get; set; }
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }

        public int KalanGunSayisi => (SozlesmeBitisTarihi - DateTime.Now).Days;
        public bool SuresiYakinlasiyorMu => DateTime.Now.AddDays(30) >= SozlesmeBitisTarihi;

        public decimal DamgaVergisiTutari { get; set; }
        public decimal KDVTevkifatiTutari { get; set; }
        public decimal StopajTutari { get; set; }
        public decimal ToplamKesintiler { get; set; }
        public decimal NetOdenecekTutar { get; set; }
    }

    public class SozlesmeDetailVM : SozlesmeListVM
    {
        public decimal ZeyilnameDahilToplamSozlesmeBedeli { get; set; }
        public DateTime SozlesmeTalepTarihi { get; set; }

        public decimal DamgaVergisiYuzde { get; set; }
        public decimal KDVTevkifatiYuzde { get; set; }
        public decimal StopajYuzde { get; set; }

        public EnumTeminatTuru EnumAvansTeminatTuru { get; set; }
        public string EnumAvansTeminatTuruAd { get; set; } = "";
        public DateTime? AvansTeminatTarihi { get; set; }
        public EnumTeminatTuru EnumKesinTeminatTuru { get; set; }
        public string EnumKesinTeminatTuruAd { get; set; } = "";
        public DateTime? KesinTeminatTarihi { get; set; }
        public decimal KesinTeminatTutari { get; set; }

        public string IsverenTemsilcisi { get; set; } = "";
        public string IsverenTemsilcisiTelefon { get; set; } = "";
        public DateTime? YerTeslimTarihi { get; set; }
        public int IsinSuresiGun { get; set; }
        public decimal HakedisOdemeDovizKuru { get; set; }
        public decimal AvansTutariYuzde { get; set; }
        public decimal AvansKesintisiYuzde { get; set; }
        public decimal IhzaratMiktariYuzde { get; set; }
        public decimal AvansTeminatMektubuMiktari { get; set; }
        public int AvansTeminatMektubuSuresiGun { get; set; }
        public decimal KesinTeminatMektubuMiktari { get; set; }
        public int KesinTeminatMektubuSuresiGun { get; set; }
        public decimal NakitTeminatYuzde { get; set; }
        public int KesinKabulSuresiGun { get; set; }
        public string Notlar { get; set; } = "";

        public string YukleniciUnvan { get; set; } = "";
        public string YukleniciAdres { get; set; } = "";
        public string YukleniciTelefon { get; set; } = "";
        public string YukleniciEmail { get; set; } = "";
        public string YukleniciVergiNo { get; set; } = "";
        public string YukleniciVergiDaire { get; set; } = "";
        public string YukleniciMersisNo { get; set; } = "";

        public decimal AvansTutari => SozlesmeBedeli * AvansTutariYuzde / 100;
        public decimal AvansKesintisi => SozlesmeBedeli * AvansKesintisiYuzde / 100;
        public decimal IhzaratMiktari => SozlesmeBedeli * IhzaratMiktariYuzde / 100;
        public decimal NakitTeminatMiktari => SozlesmeBedeli * NakitTeminatYuzde / 100;
        public DateTime? AvansTeminatBitisTarihi => AvansTeminatTarihi?.AddDays(AvansTeminatMektubuSuresiGun);
        public DateTime? KesinTeminatBitisTarihi => KesinTeminatTarihi?.AddDays(KesinTeminatMektubuSuresiGun);
        public DateTime? KesinKabulBitisTarihi => SozlesmeBitisTarihi.AddDays(KesinKabulSuresiGun);

        public List<SozlesmeDokumanVM> Dokumanlar { get; set; } = new List<SozlesmeDokumanVM>();
        public List<AltYukleniciSozlesmeListVM> AltYukleniciSozlesmeler { get; set; } = new List<AltYukleniciSozlesmeListVM>();
    }

    public class SozlesmeDokumanVM
    {
        public long Id { get; set; }
        public long SozlesmeId { get; set; }
        public long DokumanId { get; set; }
        public string DokumanAdi { get; set; } = "";
        public string DokumanYolu { get; set; } = "";
        public EnumSozlesmeDokumanTuru EnumSozlesmeDokumanTuru { get; set; }
        public string EnumSozlesmeDokumanTuruAd { get; set; } = "";
        public DateTime EklemeTarih { get; set; }
    }

    public class SozlesmeDokumanCreateModel
    {
        public long SozlesmeId { get; set; }
        public IFormFile File { get; set; }
        public EnumSozlesmeDokumanTuru EnumSozlesmeDokumanTuru { get; set; }
    }

    public class SozlesmeBilgileriRaporuVM
    {
        public string SozlesmeNo { get; set; } = "";
        public string Isveren { get; set; } = "";
        public string Yuklenici { get; set; } = "";
        public string YukleniciBilgileri { get; set; } = "";
        public string SozlesmeninKonusu { get; set; } = "";
        public string SozlesmeninCinsi { get; set; } = "";
        public string IsverenTemsilcisiVeTelefon { get; set; } = "";
        public string SozlesmeImzaTarihi { get; set; } = "";
        public string YerTeslimTarihi { get; set; } = "";
        public string IsinSuresi { get; set; } = "";
        public string IsinBitisTarihi { get; set; } = "";
        public string SozlesmeBedeli { get; set; } = "";
        public string HakedisOdemeDovizKuru { get; set; } = "";
        public string AvansTutari { get; set; } = "";
        public string AvansKesintisi { get; set; } = "";
        public string IhzaratMiktari { get; set; } = "";
        public string AvansTeminatMektubu { get; set; } = "";
        public string KesinTeminatMektubu { get; set; } = "";
        public string NakitTeminat { get; set; } = "";
        public string KesinKabulSuresi { get; set; } = "";
        public string DamgaVergisi { get; set; } = "";
        public string Stopaj { get; set; } = "";
        public string KdvTevkifati { get; set; } = "";
        public string OdemeSekli { get; set; } = "";
        public string ToplamKesintiler { get; set; } = "";
        public string NetOdenecekTutar { get; set; } = "";
    }

    // Alt Yüklenici Sözleşme DTOs
    public class AltYukleniciSozlesmeCreateModel
    {
        [Required(ErrorMessage = "Ana sözleşme seçimi zorunludur")]
        public long SozlesmeId { get; set; }

        [Required(ErrorMessage = "Tedarikci seçimi zorunludur")]
        public long TedarikciId { get; set; }

        [Required(ErrorMessage = "Sözleşme numarası zorunludur")]
        [StringLength(100, ErrorMessage = "Sözleşme numarası maksimum 100 karakter olabilir")]
        public string SozlesmeNumarasi { get; set; } = "";

        [Required(ErrorMessage = "Sözleşme konusu zorunludur")]
        [StringLength(1000, ErrorMessage = "Sözleşme konusu maksimum 1000 karakter olabilir")]
        public string SozlesmeKonusu { get; set; } = "";

        public DateTime SozlesmeImzaTarihi { get; set; }
        public DateTime SozlesmeBaslangicTarihi { get; set; }
        public DateTime SozlesmeBitisTarihi { get; set; }

        public EnumSozlesmeTuru EnumSozlesmeTuru { get; set; }
        public EnumSozlesmeImzaDurumu EnumSozlesmeImzaDurumu { get; set; }
        public EnumDovizTuru EnumDovizTuru { get; set; } = EnumDovizTuru.TRY;
        public EnumOdemeSekli EnumOdemeSekli { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Sözleşme bedeli pozitif bir değer olmalıdır")]
        public decimal SozlesmeBedeli { get; set; }

        [Range(1, 3650, ErrorMessage = "İş süresi 1-3650 gün arasında olmalıdır")]
        public int IsinSuresiGun { get; set; }

        public DateTime? YerTeslimTarihi { get; set; }

        [Range(0, 100, ErrorMessage = "Avans tutarı %0-100 arasında olmalıdır")]
        public decimal AvansTutariYuzde { get; set; }

        [Range(0, 100, ErrorMessage = "Avans kesintisi %0-100 arasında olmalıdır")]
        public decimal AvansKesintisiYuzde { get; set; }

        public EnumTeminatTuru EnumKesinTeminatTuru { get; set; }
        public DateTime? KesinTeminatTarihi { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Kesin teminat tutarı negatif olamaz")]
        public decimal KesinTeminatTutari { get; set; }

        public EnumTeminatTuru EnumAvansTeminatTuru { get; set; }
        public DateTime? AvansTeminatTarihi { get; set; }

        [StringLength(2000, ErrorMessage = "Notlar maksimum 2000 karakter olabilir")]
        public string Notlar { get; set; } = "";
    }

    public class AltYukleniciSozlesmeUpdateModel : AltYukleniciSozlesmeCreateModel
    {
        public long Id { get; set; }
        public bool IsAktif { get; set; } = true;
    }

    public class AltYukleniciSozlesmeListVM
    {
        public long Id { get; set; }
        public long SozlesmeId { get; set; }
        public long TedarikciId { get; set; }
        public string TedarikciAd { get; set; } = "";
        public string SozlesmeNumarasi { get; set; } = "";
        public string SozlesmeKonusu { get; set; } = "";
        public DateTime SozlesmeImzaTarihi { get; set; }
        public DateTime SozlesmeBaslangicTarihi { get; set; }
        public DateTime SozlesmeBitisTarihi { get; set; }
        public EnumSozlesmeTuru EnumSozlesmeTuru { get; set; }
        public string EnumSozlesmeTuruAd { get; set; } = "";
        public EnumSozlesmeImzaDurumu EnumSozlesmeImzaDurumu { get; set; }
        public string EnumSozlesmeImzaDurumuAd { get; set; } = "";
        public EnumDovizTuru EnumDovizTuru { get; set; }
        public string EnumDovizTuruAd { get; set; } = "";
        public EnumOdemeSekli EnumOdemeSekli { get; set; }
        public string EnumOdemeSekliAd { get; set; } = "";
        public decimal SozlesmeBedeli { get; set; }
        public int IsinSuresiGun { get; set; }
        public DateTime? YerTeslimTarihi { get; set; }
        public decimal AvansTutariYuzde { get; set; }
        public decimal AvansKesintisiYuzde { get; set; }
        public EnumTeminatTuru EnumKesinTeminatTuru { get; set; }
        public string EnumKesinTeminatTuruAd { get; set; } = "";
        public DateTime? KesinTeminatTarihi { get; set; }
        public decimal KesinTeminatTutari { get; set; }
        public EnumTeminatTuru EnumAvansTeminatTuru { get; set; }
        public string EnumAvansTeminatTuruAd { get; set; } = "";
        public DateTime? AvansTeminatTarihi { get; set; }
        public string Notlar { get; set; } = "";
        public bool IsAktif { get; set; }
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
        public int AtananPozSayisi { get; set; }

        public string AnaSozlesmeNumarasi { get; set; } = "";
        public string ProjeAdi { get; set; } = "";

        public decimal AvansTutari => SozlesmeBedeli * AvansTutariYuzde / 100;
        public decimal AvansKesintisi => SozlesmeBedeli * AvansKesintisiYuzde / 100;
        public DateTime? AvansTeminatBitisTarihi => AvansTeminatTarihi?.AddYears(1);
        public DateTime? KesinTeminatBitisTarihi => KesinTeminatTarihi?.AddYears(1);

        public int KalanGunSayisi => (SozlesmeBitisTarihi - DateTime.Now).Days;
        public bool SuresiYakinlasiyorMu => DateTime.Now.AddDays(30) >= SozlesmeBitisTarihi;
    }

    public class AltYukleniciSozlesmeDetailVM : AltYukleniciSozlesmeListVM
    {
        public string AnaSozlesmeKonusu { get; set; } = "";
        public string ProjeIsverenUnvan { get; set; } = "";
        public List<AltYukleniciPozAtamaListVM> AtananPozlar { get; set; } = new List<AltYukleniciPozAtamaListVM>();
    }

    public class AltYukleniciPozAtamaCreateModel
    {
        public long AltYukleniciSozlesmeId { get; set; }
        public List<long> PozMetrajIds { get; set; } = new List<long>();
    }

    public class AltYukleniciPozAtamaListVM
    {
        public long Id { get; set; }
        public long AltYukleniciSozlesmeId { get; set; }
        public long PozMetrajId { get; set; }
        public long? IsGrubuId { get; set; }
        public string IsGrubuAd { get; set; } = "";
        public string IsGrubuFullPath { get; set; } = "";
        public string PozNo { get; set; } = "";
        public string ImalatinCinsi { get; set; } = "";
        public string Mahal { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public string EnumBirimAd { get; set; } = "";

        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal ToplamTutar { get; set; }

        public decimal OriginalMiktar { get; set; }
        public decimal OriginalBirimFiyat { get; set; }
        public decimal KalanMiktar { get; set; }

        public DateTime AtamaTarihi { get; set; }
        public string Notlar { get; set; } = "";

        public bool IsEditing { get; set; } = false;
    }

    public class PozMetrajWithoutAltYukleniciVM
    {
        public long Id { get; set; }
        public long? IsGrubuId { get; set; }
        public string IsGrubuAd { get; set; } = "";
        public string IsGrubuFullPath { get; set; } = "";
        public string PozNo { get; set; } = "";
        public string ImalatinCinsi { get; set; } = "";
        public string Mahal { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public string EnumBirimAd { get; set; } = "";

        public decimal OriginalMiktar { get; set; }
        public decimal AssignedMiktar { get; set; }
        public decimal AvailableMiktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal ToplamTutar { get; set; }

        public bool IsSelected { get; set; } = false;
        public decimal SelectedMiktar { get; set; } = 0;
        public decimal? CustomBirimFiyat { get; set; }
    }

    public class AltYukleniciPozAtamaFilterModel
    {
        public long AltYukleniciSozlesmeId { get; set; }
        public long? IsGrubuId { get; set; }
        public bool IncludeChildGroups { get; set; } = false;
        public string Mahal { get; set; } = "";
        public string Query { get; set; } = "";
    }

    public class PozMetrajAvailableFilterModel
    {
        public long YaklasikMaliyetId { get; set; }
        public long? IsGrubuId { get; set; }
        public bool IncludeChildGroups { get; set; } = false;
        public string Mahal { get; set; } = "";
        public string Query { get; set; } = "";
    }

    public class AltYukleniciIsGrubuSummaryVM
    {
        public long IsGrubuId { get; set; }
        public string IsGrubuAd { get; set; } = "";
        public string IsGrubuFullPath { get; set; } = "";
        public int PozSayisi { get; set; }
        public decimal ToplamTutar { get; set; }
        public decimal Yuzde { get; set; }
    }

    public class AltYukleniciSozlesmeSummaryVM
    {
        public long AltYukleniciSozlesmeId { get; set; }
        public string TedarikciAd { get; set; } = "";
        public string SozlesmeNumarasi { get; set; } = "";
        public decimal ToplamAtananTutar { get; set; }
        public int ToplamAtananPozSayisi { get; set; }
        public List<AltYukleniciIsGrubuSummaryVM> IsGrubuSummaries { get; set; } = new List<AltYukleniciIsGrubuSummaryVM>();
    }

    public class PartialPozAssignmentModel
    {
        public long PozMetrajId { get; set; }
        public decimal AssignedMiktar { get; set; }
        public decimal? CustomBirimFiyat { get; set; }
        public string Notlar { get; set; } = "";
    }

    public class UpdateAssignedPozModel
    {
        public long PozAtamaId { get; set; }
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public string Notlar { get; set; } = "";
    }

    public class PartialAssignmentRequest
    {
        public long AltYukleniciSozlesmeId { get; set; }
        public List<PartialPozAssignmentModel> Assignments { get; set; } = new();
    }

    public class AssignmentValidationResponse
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<AssignmentValidationItem> ValidationItems { get; set; } = new();
    }

    public class AssignmentValidationItem
    {
        public long PozMetrajId { get; set; }
        public string PozNo { get; set; } = "";
        public decimal RequestedMiktar { get; set; }
        public decimal AvailableMiktar { get; set; }
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = "";
    }

    // Financial Calculation Models
    public class FinancialCalculationModel
    {
        public decimal SozlesmeBedeli { get; set; }
        public decimal AvansTutariYuzde { get; set; }
        public decimal AvansKesintisiYuzde { get; set; }
        public decimal IhzaratMiktariYuzde { get; set; }
        public decimal NakitTeminatYuzde { get; set; }
        public decimal DamgaVergisiYuzde { get; set; }
        public decimal StopajYuzde { get; set; }
        public decimal KDVTevkifatiYuzde { get; set; }
    }

    public class FinancialCalculationResultModel
    {
        public decimal AvansTutari { get; set; }
        public decimal AvansKesintisi { get; set; }
        public decimal IhzaratMiktari { get; set; }
        public decimal NakitTeminatMiktari { get; set; }
        public decimal DamgaVergisiTutari { get; set; }
        public decimal KDVTevkifatiTutari { get; set; }
        public decimal StopajTutari { get; set; }
        public decimal ToplamKesintiler { get; set; }
        public decimal NetOdenecekTutar { get; set; }
    }

    // Contract Validation Models
    public class ContractDateValidationModel
    {
        public DateTime SozlesmeImzaTarihi { get; set; }
        public DateTime? YerTeslimTarihi { get; set; }
        public DateTime SozlesmeBaslangicTarihi { get; set; }
        public DateTime SozlesmeBitisTarihi { get; set; }
        public int IsinSuresiGun { get; set; }
    }

    public class ContractDateValidationResultModel
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public int CalculatedDuration { get; set; }
        public string Message { get; set; } = "";
    }

    // Bulk Operations Models
    public class BulkContractOperationModel
    {
        public List<long> SozlesmeIds { get; set; } = new List<long>();
        public string Operation { get; set; } = "";
    }

    public class BulkContractOperationResultModel
    {
        public string Message { get; set; } = "";
        public List<BulkContractOperationItemResult> Results { get; set; } = new List<BulkContractOperationItemResult>();
        public int SuccessCount { get; set; }
        public int FailCount { get; set; }
    }

    public class BulkContractOperationItemResult
    {
        public long SozlesmeId { get; set; }
        public bool IsSuccess { get; set; }
        public string FileName { get; set; } = "";
        public string FileData { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
    }

    // Contract Summary Models
    public class ContractSummaryModel
    {
        public int TotalContracts { get; set; }
        public int ActiveContracts { get; set; }
        public int SignedContracts { get; set; }
        public int PendingSignature { get; set; }
        public int ExpiringContracts { get; set; }
        public decimal TotalContractValue { get; set; }
        public decimal TotalNetPayable { get; set; }
        public decimal TotalDeductions { get; set; }
        public List<ContractsByProjectModel> ContractsByProjects { get; set; } = new List<ContractsByProjectModel>();
        public List<ContractsByContractorModel> ContractsByContractors { get; set; } = new List<ContractsByContractorModel>();
    }

    public class ContractsByProjectModel
    {
        public long ProjeId { get; set; }
        public string ProjeAdi { get; set; } = "";
        public int ContractCount { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class ContractsByContractorModel
    {
        public long SirketId { get; set; }
        public string SirketAd { get; set; } = "";
        public int ContractCount { get; set; }
        public decimal TotalValue { get; set; }
    }

    // Filter Models
    public class SozlesmeFilterModel
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public long? ProjeId { get; set; }
        public string Query { get; set; } = "";
        public long? SirketId { get; set; }
        public long? TaserconId { get; set; }
        public EnumSozlesmeTuru? SozlesmeTuru { get; set; }
        public EnumSozlesmeImzaDurumu? ImzaDurumu { get; set; }
        public EnumOdemeSekli? OdemeSekli { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsAktif { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
    }

    public class SozlesmeFilterResultModel
    {
        public int TotalCount { get; set; }
        public List<SozlesmeListVM> Datas { get; set; } = new List<SozlesmeListVM>();
        public ContractSummaryModel Summary { get; set; } = new ContractSummaryModel();
    }

    // Request Models for API
    public class ContractDateValidationRequest
    {
        public DateTime SozlesmeImzaTarihi { get; set; }
        public DateTime? YerTeslimTarihi { get; set; }
        public DateTime SozlesmeBaslangicTarihi { get; set; }
        public DateTime SozlesmeBitisTarihi { get; set; }
        public int IsinSuresiGun { get; set; }
    }

    public class FinancialCalculationRequest
    {
        public decimal SozlesmeBedeli { get; set; }
        public decimal AvansTutariYuzde { get; set; }
        public decimal AvansKesintisiYuzde { get; set; }
        public decimal IhzaratMiktariYuzde { get; set; }
        public decimal NakitTeminatYuzde { get; set; }
        public decimal DamgaVergisiYuzde { get; set; }
        public decimal StopajYuzde { get; set; }
        public decimal KDVTevkifatiYuzde { get; set; }
    }

    public class BulkWordGenerationRequest
    {
        public List<long> SozlesmeIds { get; set; } = new List<long>();
    }

    public class BulkWordGenerationResult
    {
        public long SozlesmeId { get; set; }
        public bool IsSuccess { get; set; }
        public string FileName { get; set; } = "";
        public string FileData { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
    }

    public class BulkPdfGenerationRequest
    {
        public List<long> SozlesmeIds { get; set; } = new List<long>();
    }

    public class BulkPdfGenerationResult
    {
        public long SozlesmeId { get; set; }
        public bool IsSuccess { get; set; }
        public string FileName { get; set; } = "";
        public string FileData { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
    }

    // Alt Yüklenici specific request models
    public class AltYukleniciDateValidationRequest
    {
        public DateTime SozlesmeImzaTarihi { get; set; }
        public DateTime? YerTeslimTarihi { get; set; }
        public DateTime SozlesmeBaslangicTarihi { get; set; }
        public DateTime SozlesmeBitisTarihi { get; set; }
    }

    public class AltYukleniciAmountCalculationRequest
    {
        public decimal SozlesmeBedeli { get; set; }
        public decimal AvansTutariYuzde { get; set; }
        public decimal AvansKesintisiYuzde { get; set; }
        public decimal KesinTeminatTutari { get; set; }
    }

    public class AltYukleniciBulkWordGenerationRequest
    {
        public List<long> AltYukleniciSozlesmeIds { get; set; } = new List<long>();
    }

    public class AltYukleniciBulkPdfGenerationRequest
    {
        public List<long> AltYukleniciSozlesmeIds { get; set; } = new List<long>();
    }
}