using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TedarikciKategoriConfiguration : IEntityTypeConfiguration<TedarikciKategori>
    {
        public void Configure(EntityTypeBuilder<TedarikciKategori> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TedarikciKategoris");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Tedarikci)
                .WithMany(t => t.TedarikciKategoris)
                .HasForeignKey(d => d.TedarikciId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Kategori)
                .WithMany(t => t.TedarikciKategoris)
                .HasForeignKey(d => d.KategoriId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
