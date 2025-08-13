// src\Core\Bilicisoft.Ozerka.OfferApp.Application\DTOs\YaklasikMaliyets\YaklasikMaliyetDTO.cs (UPDATED)
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs; 
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets
{
    public class YaklasikMaliyetCreateModel
    {
        public long ProjeId { get; set; }
        public string Ad { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public decimal MuteahhitKarOrani { get; set; } = 25.0M;
    }

    public class YaklasikMaliyetUpdateModel : YaklasikMaliyetCreateModel
    {
        public long Id { get; set; }
    }

    public class YaklasikMaliyetListVM
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public string ProjeAdi { get; set; } = "";
        public string Ad { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public decimal ToplamMaliyet { get; set; }
        public decimal MuteahhitKarOrani { get; set; }
        public decimal MuteahhitKarTutari { get; set; }
        public decimal GenelToplam { get; set; }
        public bool IsAktif { get; set; }
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }

    public class YaklasikMaliyetDetailVM : YaklasikMaliyetListVM
    {
        public List<PozMetrajVM> PozMetrajlar { get; set; } = new List<PozMetrajVM>(); 
        public List<DigerGiderVM> DigerGiderler { get; set; } = new List<DigerGiderVM>();
    }

    public class DigerGiderCreateModel
    {
        public long YaklasikMaliyetId { get; set; }
        public EnumGiderTuru EnumGiderTuru { get; set; }
        public string GiderAdi { get; set; } = "";
        public string GiderKodu { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public decimal Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public int Sure { get; set; }
    }

    public class DigerGiderUpdateModel : DigerGiderCreateModel
    {
        public long Id { get; set; }
    }

    public class DigerGiderVM
    {
        public long Id { get; set; }
        public long YaklasikMaliyetId { get; set; }
        public EnumGiderTuru EnumGiderTuru { get; set; }
        public string EnumGiderTuruAd { get; set; } = "";
        public string GiderAdi { get; set; } = "";
        public string GiderKodu { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public string EnumBirimAd { get; set; } = "";
        public decimal Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public int Sure { get; set; }
        public decimal Tutar { get; set; }
    }

    public class YaklasikMaliyetOzetVM
    {
        public int ProjePozSayisi { get; set; }
        public int ProjeMahalSayisi { get; set; }
        public int MetrajGirilmeyenMahalSayisi { get; set; }
        public int MahaldekiPozSayisi { get; set; }
        public int MahaldekiMiktariSifirOlanPozSayisi { get; set; }
        public int AltYukleniciyeAtananPozSayisi { get; set; }
        public int BostaPozSayisi { get; set; }
        public decimal InsaatVeAltyapiImalatlariToplamTutar { get; set; }
        public decimal MekanikImalatlarToplamTutar { get; set; }
        public decimal InsaatMekanikAltyapiPursantajToplam { get; set; }
        public decimal InsaatMekanikAltyapiMaliyetToplam { get; set; }
        public List<IsGrubuMaliyetOzetVM> IsGrubuOzetleri { get; set; } = new List<IsGrubuMaliyetOzetVM>();
    }

    public class IsGrubuMaliyetOzetVM
    {
        public long IsGrubuId { get; set; }
        public string IsGrubuAd { get; set; } = "";
        public string IsGrubuFullPath { get; set; } = "";
        public int PozSayisi { get; set; }
        public decimal ToplamMaliyet { get; set; }
        public decimal Yuzde { get; set; }
    }

    public class PursantajTablosuVM
    {
        public decimal InsaatYuzdesi { get; set; }
        public decimal MakinaTesisatiYuzdesi { get; set; }
        public decimal ElektrikYuzdesi { get; set; }
        public decimal AltyapiYuzdesi { get; set; }
        public List<IsGrubuPursantajVM> IsGrubuPursantajlari { get; set; } = new List<IsGrubuPursantajVM>();
    }

    public class IsGrubuPursantajVM
    {
        public long IsGrubuId { get; set; }
        public string IsGrubuAd { get; set; } = "";
        public string IsGrubuFullPath { get; set; } = "";
        public decimal Yuzde { get; set; }
        public decimal Tutar { get; set; }
    }
}