using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes
{
    // DTOs for project management
    public class ProjeCreateModel
    {
        public string ProjeKod { get; set; }
        public string ProjeAdi { get; set; }
        public string KisaAd { get; set; } = "";
        public DateTime? SonTarih { get; set; }
        public string Notlar { get; set; } = "";
        public long MusteriId { get; set; }
        public long SirketId { get; set; }
        // Removed SantiyeId completely
    }

    public class ProjeUpdateModel : ProjeCreateModel
    {
        public long Id { get; set; }
    }

    public class ProjeListVM
    {
        public long Id { get; set; }
        public string ProjeKod { get; set; }
        public string ProjeAdi { get; set; }
        public string KisaAd { get; set; }
        public DateTime? SonTarih { get; set; }
        public string Notlar { get; set; }
        public EnumProjeDurum EnumProjeDurum { get; set; }
        public string EnumProjeDurumAd { get; set; }
        public long MusteriId { get; set; }
        public string MusteriUnvan { get; set; }
        public long SirketId { get; set; }
        public string SirketAd { get; set; }
        public long? SantiyeId { get; set; } // Keep for backward compatibility but optional
        public string SantiyeAd { get; set; } // Keep for backward compatibility but optional
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }

    public class ProjeDetailVM
    {
        public long Id { get; set; }
        public string ProjeKod { get; set; }
        public string ProjeAdi { get; set; }
        public string KisaAd { get; set; }
        public DateTime? SonTarih { get; set; }
        public string Notlar { get; set; }
        public EnumProjeDurum EnumProjeDurum { get; set; }
        public string EnumProjeDurumAd { get; set; }
        public long MusteriId { get; set; }
        public string MusteriUnvan { get; set; }
        public long SirketId { get; set; }
        public string SirketAd { get; set; }
        public long? SantiyeId { get; set; } // Keep for backward compatibility but optional
        public string SantiyeAd { get; set; } // Keep for backward compatibility but optional
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
        public List<ProjeOnayVM> ProjeOnays { get; set; }
        public List<ProjeYetkiliKisiVM> ProjeYetkiliKisis { get; set; }
    }

    public class ProjeOnayVM
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public long OnaylayanId { get; set; }
        public string OnaylayanAdSoyad { get; set; }
        public EnumProjeOnayDurumu EnumProjeOnayDurumu { get; set; }
        public string EnumProjeOnayDurumuAd { get; set; }
        public DateTime OnayTarihi { get; set; }
        public string OnayAciklamasi { get; set; }
        public EnumProjeOnayTuru EnumProjeOnayTuru { get; set; }
        public string EnumProjeOnayTuruAd { get; set; }
    }

    public class ProjeYetkiliKisiVM
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public long UserId { get; set; }
        public string UserAdSoyad { get; set; }
        public EnumProjeRolu EnumProjeRolu { get; set; }
        public string EnumProjeRoluAd { get; set; }
        public string OzelNot { get; set; }
    }

    public class ProjeYetkiliKisiCreateModel
    {
        public long ProjeId { get; set; }
        public long UserId { get; set; }
        public EnumProjeRolu EnumProjeRolu { get; set; }
        public string OzelNot { get; set; } = "";
    }

    public class ProjeYetkiliKisiUpdateModel : ProjeYetkiliKisiCreateModel
    {
        public long Id { get; set; }
    }

    public class ProjeSendToApprovalModel
    {
        public long ProjeId { get; set; }
        public string Aciklama { get; set; }
    }

    public class ProjeApprovalModel
    {
        public long ProjeId { get; set; }
        public long OnaylayanId { get; set; }
        public EnumProjeOnayTuru EnumProjeOnayTuru { get; set; }
        public string Aciklama { get; set; }
        public bool IsApproved { get; set; }
    }

    public class ProjeApprovalPendingVM
    {
        public long Id { get; set; }
        public string ProjeKod { get; set; }
        public string ProjeAdi { get; set; }
        public string KisaAd { get; set; }
        public string MusteriUnvan { get; set; }
        public string SirketAd { get; set; }
        public DateTime EklemeTarih { get; set; }
        public string TalepEden { get; set; }
    }

    public class DokumanKlasorVM
    {
        public string KlasorYolu { get; set; }
        public string KlasorAdi { get; set; }
        public bool IsKlasor { get; set; }
        public bool HasFiles { get; set; }
        public bool HasSubfolders { get; set; }
        public List<DokumanKlasorVM> AltKlasorler { get; set; }
        public List<DokumanVM> Dokumanlar { get; set; }
    }

    public class DokumanVM
    {
        public long Id { get; set; }
        public string DokumanAdi { get; set; }
        public string DokumanYolu { get; set; }
        public string DokumanTuru { get; set; }
        public DateTime EklemeTarih { get; set; }
        public string EkleyenAdSoyad { get; set; }
    }
}