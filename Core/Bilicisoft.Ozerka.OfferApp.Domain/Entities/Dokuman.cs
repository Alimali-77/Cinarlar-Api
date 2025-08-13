using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Dokuman : BaseEntity
    {
        public string Base64String { get; set; }
        public string Type { get; set; }
        public string Ad { get; set; }

        // Existing navigation properties
        public ICollection<TalepDokuman> TalepDokumans { get; set; }
        public ICollection<TalepTeklifDokuman> TalepTeklifDokumans { get; set; }

        // Added navigation properties to match relationships in other entities
        public ICollection<ProjeDokuman> ProjeDokumans { get; set; }
        public ICollection<IhaleDokuman> IhaleDokumans { get; set; }
        public ICollection<SozlesmeDokuman> SozlesmeDokumans { get; set; }
    }
}