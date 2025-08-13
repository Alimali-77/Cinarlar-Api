using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes
{
    public class AltYukleniciSozlesmeBilgileriRaporuVM
    {
        public string SozlesmeNo { get; set; } = "";
        public string AnaSozlesmeNo { get; set; } = "";
        public string Isveren { get; set; } = "";
        public string IsverenBilgileri { get; set; } = "";
        public string AltYuklenici { get; set; } = "";
        public string AltYukleniciBilgileri { get; set; } = "";
        public string SozlesmeninKonusu { get; set; } = "";
        public string SozlesmeninCinsi { get; set; } = "";
        public string SozlesmeImzaTarihi { get; set; } = "";
        public string YerTeslimTarihi { get; set; } = "";
        public string IsinSuresi { get; set; } = "";
        public string IsinBitisTarihi { get; set; } = "";
        public string SozlesmeBedeli { get; set; } = "";
        public string AvansTutari { get; set; } = "";
        public string AvansKesintisi { get; set; } = "";
        public string KesinTeminatMektubu { get; set; } = "";
        public string AvansTeminatMektubu { get; set; } = "";
        public string OdemeSekli { get; set; } = "";
        public string DovizTuru { get; set; } = "";
        public string NetOdenecekTutar { get; set; } = "";
        public string ProjeAdi { get; set; } = "";
        public string Notlar { get; set; } = "";
    }

    public class AltYukleniciFinancialCalculationModel
    {
        public decimal SozlesmeBedeli { get; set; }
        public decimal AvansTutariYuzde { get; set; }
        public decimal AvansKesintisiYuzde { get; set; }
        public decimal KesinTeminatTutari { get; set; }
    }

    public class AltYukleniciFinancialCalculationResultModel
    {
        public decimal AvansTutari { get; set; }
        public decimal AvansKesintisi { get; set; }
        public decimal KesinTeminatTutari { get; set; }
        public decimal NetOdenecekTutar { get; set; }
    }

    public class AltYukleniciContractSummaryModel
    {
        public int TotalAltYukleniciContracts { get; set; }
        public int ActiveAltYukleniciContracts { get; set; }
        public int SignedAltYukleniciContracts { get; set; }
        public int PendingSignatureAltYukleniciContracts { get; set; }
        public int ExpiringAltYukleniciContracts { get; set; }
        public decimal TotalAltYukleniciContractValue { get; set; }
        public decimal TotalAltYukleniciNetPayable { get; set; }
        public decimal TotalAltYukleniciDeductions { get; set; }
        public List<AltYukleniciContractsBySozlesmeModel> ContractsByMainSozlesmes { get; set; } = new List<AltYukleniciContractsBySozlesmeModel>();
        public List<AltYukleniciContractsByTedarikciModel> ContractsByTedarikcis { get; set; } = new List<AltYukleniciContractsByTedarikciModel>();
    }

    public class AltYukleniciContractsBySozlesmeModel
    {
        public long SozlesmeId { get; set; }
        public string SozlesmeNumarasi { get; set; } = "";
        public string ProjeAdi { get; set; } = "";
        public int AltYukleniciContractCount { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class AltYukleniciContractsByTedarikciModel
    {
        public long TedarikciId { get; set; }
        public string TedarikciAd { get; set; } = "";
        public int AltYukleniciContractCount { get; set; }
        public decimal TotalValue { get; set; }
    }
}