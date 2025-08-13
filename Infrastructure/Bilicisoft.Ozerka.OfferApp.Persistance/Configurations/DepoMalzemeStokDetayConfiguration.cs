using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class DepoMalzemeStokDetayConfiguration : IEntityTypeConfiguration<DepoMalzemeStokDetay>
    {
        public void Configure(EntityTypeBuilder<DepoMalzemeStokDetay> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("DepoMalzemeStokDetays");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.DepoMalzemeStok)
                .WithMany(t => t.DepoMalzemeStokDetays)
                .HasForeignKey(d => d.DepoMalzemeStokId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
