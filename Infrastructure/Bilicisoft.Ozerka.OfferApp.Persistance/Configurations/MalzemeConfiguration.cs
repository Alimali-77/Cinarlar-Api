using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations;

public class MalzemeConfiguration : IEntityTypeConfiguration<Malzeme>
{
    public void Configure(EntityTypeBuilder<Malzeme> builder)
    {
        builder.HasKey(b => b.Id);

        //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

        builder.ToTable("Malzemes");

        //builder.Property(b => b.Id).HasColumnName("Id");

        builder.HasOne(t => t.Kategori)
            .WithMany(t => t.Malzemes)
            .HasForeignKey(d => d.KategoriId).OnDelete(DeleteBehavior.Restrict);
    }
}
