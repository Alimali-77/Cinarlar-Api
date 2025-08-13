using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepMalzemeDetayConfiguration : IEntityTypeConfiguration<TalepMalzemeDetay>
    {
        public void Configure(EntityTypeBuilder<TalepMalzemeDetay> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepMalzemeDetays");

            //builder.Property(b => b.Id).HasColumnName("Id");

            //builder
            //.Property(p => p.BirimFiyat)
            //.HasPrecision(10, 2); // DECIMAL(10, 2) gibi bir hassasiyet belirleme

           // builder
           //.Property(p => p.ToplamFiyat)
           //.HasPrecision(10, 2); // DECIMAL(10, 2) gibi bir hassasiyet belirleme

           // builder
           //.Property(p => p.Miktar)
           //.HasPrecision(10, 2); // DECIMAL(10, 2) gibi bir hassasiyet belirleme

            builder.HasOne(t => t.TalepTeklif)
                .WithMany(t => t.TalepMalzemeDetays)
                .HasForeignKey(d => d.TalepTeklifId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.TalepMalzeme)
               .WithMany(t => t.TalepMalzemeDetays)
               .HasForeignKey(d => d.TalepMalzemeId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
