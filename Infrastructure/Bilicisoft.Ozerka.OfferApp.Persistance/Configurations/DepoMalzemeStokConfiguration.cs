using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class DepoMalzemeStokConfiguration : IEntityTypeConfiguration<DepoMalzemeStok>
    {
        public void Configure(EntityTypeBuilder<DepoMalzemeStok> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("DepoMalzemeStoks");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Malzeme)
                .WithMany(t => t.DepoMalzemeStoks)
                .HasForeignKey(d => d.MalzemeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Depo)
               .WithMany(t => t.DepoMalzemeStoks)
               .HasForeignKey(d => d.DepoId).OnDelete(DeleteBehavior.Restrict);

            //builder.HasOne(t => t.Kategori)
            //   .WithMany(t => t.DepoMalzemeStoks)
            //   .HasForeignKey(d => d.KategoriId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
