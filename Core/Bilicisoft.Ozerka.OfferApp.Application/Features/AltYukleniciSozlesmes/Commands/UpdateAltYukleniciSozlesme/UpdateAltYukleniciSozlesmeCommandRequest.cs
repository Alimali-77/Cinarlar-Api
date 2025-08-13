using MediatR;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Commands.UpdateAltYukleniciSozlesme
{
    public class UpdateAltYukleniciSozlesmeCommandRequest : IRequest<UpdateAltYukleniciSozlesmeCommandResponse>
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "Ana sözleşme seçimi zorunludur")]
        public long SozlesmeId { get; set; }

        [Required(ErrorMessage = "Tedarikci seçimi zorunludur")]
        public long TedarikciId { get; set; }

        [Required(ErrorMessage = "Sözleşme numarası zorunludur")]
        [StringLength(100, ErrorMessage = "Sözleşme numarası maksimum 100 karakter olabilir")]
        public string SozlesmeNumarasi { get; set; }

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

        public bool IsAktif { get; set; } = true;
    }
}