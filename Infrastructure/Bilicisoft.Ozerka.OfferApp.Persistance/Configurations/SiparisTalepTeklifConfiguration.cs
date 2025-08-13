using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class SiparisTalepTeklifConfiguration : IEntityTypeConfiguration<SiparisTalepTeklif>
    {
        public void Configure(EntityTypeBuilder<SiparisTalepTeklif> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("SiparisTalepTeklifs");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.TalepTeklif)
                .WithMany(t => t.SiparisTalepTeklifs)
                .HasForeignKey(d => d.TalepTeklifId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
