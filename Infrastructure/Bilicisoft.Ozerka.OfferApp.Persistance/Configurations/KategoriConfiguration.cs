using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations;

public class KategoriConfiguration : IEntityTypeConfiguration<Kategori>
{
    public void Configure(EntityTypeBuilder<Kategori> builder)
    {
        builder.HasKey(b => b.Id);

        //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

        builder.ToTable("Kategoris");

        //builder.Property(b => b.Id).HasColumnName("Id");

        builder.HasOne(t => t.Kategori1)
            .WithMany(t => t.Kategoris)
            .HasForeignKey(d => d.UstKategoriId).OnDelete(DeleteBehavior.Restrict);
    }
}
