using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepTeklif : BaseEntity
    {
        public string TalepTeklifNo { get; set; } = "";
        public long TedarikciId { get; set; }
        public long TalepId { get; set; }
        public bool IsNakliye { get; set; }
        public DateTime TeslimTarih { get; set; }
        public EnumVade? EnumVade { get; set; }
        public EnumOdemeSekli? EnumOdemeSekli { get; set; }
        public bool IsSelect { get; set; } = false;
        public Talep Talep { get; set; }
        public Tedarikci Tedarikci { get; set; }
        public ICollection<TalepMalzemeDetay> TalepMalzemeDetays { get; set; }
        public ICollection<TalepTeklifDokuman> TalepTeklifDokumans { get; set; }
        public ICollection<SiparisTalepTeklif> SiparisTalepTeklifs { get; set; }
    }
}
