using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepMalzemeDetay : BaseEntity
    {
        public bool IsSelect { get; set; } = false;
        public long TalepMalzemeId { get; set; }
        //public long TedarikciId { get; set; }
        //public long? TalepId { get; set; } // Öylesine !
        public long? UstTalepId { get; set; } // Öylesine !
        //public long TalepId { get; set; }
        public long TalepTeklifId { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; } = "";
        public string AciklamaTedarikci { get; set; } = "";
        public string Marka { get; set; } = "";
        public double Miktar { get; set; }
        public double GelenMiktar { get; set; } = 0;
        public double Kdv { get; set; }
        public EnumKdv EnumKdv { get; set; }
        public double BirimFiyat { get; set; }
        public double ToplamFiyat { get; set; }
        public EnumParaBirim EnumParaBirim { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public EnumOdemeSekli EnumOdemeSekli { get; set; }
        public EnumVade EnumVade { get; set; }
        public EnumTalepMalzemeDetayDurum EnumTalepMalzemeDetayDurum { get; set; } = EnumTalepMalzemeDetayDurum.Degerlendiriliyor;
        //public Talep Talep { get; set; }
        public TalepTeklif TalepTeklif { get; set; }
        public TalepMalzeme TalepMalzeme { get; set; }
        //public Tedarikci Tedarikci { get; set; }
        //public ICollection<TalepMalzemeDetayYorum>? TalepMalzemeDetayYorums { get; set; }
        public ICollection<TalepMalzemeDetayKontrol> TalepMalzemeDetayKontrols { get; set; }
    }
}
