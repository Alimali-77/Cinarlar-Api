// src\Core\Bilicisoft.Ozerka.OfferApp.Domain\Entities\IsGrubu.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class IsGrubu : BaseEntity
    {
        public long ProjeId { get; set; }
        public long? ParentId { get; set; }
        public string Ad { get; set; } = "";
        public string Kod { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public int Seviye { get; set; } = 0;
        public int Sira { get; set; } = 0;
        public string FullPath { get; set; } = "";
        public bool HasChildren { get; set; } = false;

        // Navigation properties
        public Proje Proje { get; set; }
        public IsGrubu Parent { get; set; }
        public ICollection<IsGrubu> Children { get; set; } = new List<IsGrubu>();
        public ICollection<Poz> Pozs { get; set; } = new List<Poz>();
    }
}