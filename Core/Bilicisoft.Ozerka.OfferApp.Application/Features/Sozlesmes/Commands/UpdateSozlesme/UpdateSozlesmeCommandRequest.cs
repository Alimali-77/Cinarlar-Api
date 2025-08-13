using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Commands.UpdateSozlesme
{
    public class UpdateSozlesmeCommandRequest : IRequest<UpdateSozlesmeCommandResponse>
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Proje seçimi zorunludur")]
        public long ProjeId { get; set; }

        [Required(ErrorMessage = "Yüklenici seçimi zorunludur")]
        public long SirketId { get; set; } // UPDATED: Required field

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

        // UPDATED: Percentage-based tax fields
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

        public bool IsAktif { get; set; } = true;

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
}