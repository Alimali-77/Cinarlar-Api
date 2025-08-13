using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepMalzemeDetayKontrolConfiguration : IEntityTypeConfiguration<TalepMalzemeDetayKontrol>
    {
        public void Configure(EntityTypeBuilder<TalepMalzemeDetayKontrol> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepMalzemeDetayKontrols");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.TalepMalzemeDetay)
                .WithMany(t => t.TalepMalzemeDetayKontrols)
                .HasForeignKey(d => d.TalepMalzemeDetayId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
