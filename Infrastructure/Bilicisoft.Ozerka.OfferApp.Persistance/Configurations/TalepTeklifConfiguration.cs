using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepTeklifConfiguration : IEntityTypeConfiguration<TalepTeklif>
    {
        public void Configure(EntityTypeBuilder<TalepTeklif> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepTeklifs");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Talep)
                .WithMany(t => t.TalepTeklifs)
                .HasForeignKey(d => d.TalepId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Tedarikci)
                .WithMany(t => t.TalepTeklifs)
                .HasForeignKey(d => d.TedarikciId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
