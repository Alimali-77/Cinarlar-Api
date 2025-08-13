
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class SozlesmeDokuman : BaseEntity
    {
        public long SozlesmeId { get; set; }
        public long DokumanId { get; set; }
        public EnumSozlesmeDokumanTuru EnumSozlesmeDokumanTuru { get; set; }

        // Navigation properties
        public Sozlesme Sozlesme { get; set; }
        public Dokuman Dokuman { get; set; }
    }
}
