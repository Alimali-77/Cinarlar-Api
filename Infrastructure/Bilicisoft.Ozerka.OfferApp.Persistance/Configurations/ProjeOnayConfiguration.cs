using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class ProjeOnayConfiguration : IEntityTypeConfiguration<ProjeOnay>
    {
        public void Configure(EntityTypeBuilder<ProjeOnay> builder)
        {
            builder.HasKey(p => p.Id);
            builder.ToTable("ProjeOnays");

            // Properties
            builder.Property(p => p.ProjeId)
                .IsRequired();

            builder.Property(p => p.OnaylayanId)
                .IsRequired();

            builder.Property(p => p.EnumProjeOnayDurumu)
                .IsRequired()
                .HasDefaultValue(EnumProjeOnayDurumu.Bekliyor);

            builder.Property(p => p.OnayTarihi)
                .IsRequired();

            builder.Property(p => p.OnayAciklamasi)
                .HasMaxLength(2000)
                .HasDefaultValue("");

            builder.Property(p => p.EnumProjeOnayTuru)
                .IsRequired();

            // REMOVED: Duplicate relationship configuration - this is now only in ProjeConfiguration

            // Only configure the User relationship here since it's not defined elsewhere
            builder.HasOne(p => p.Onaylayan)
                .WithMany()
                .HasForeignKey(p => p.OnaylayanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(p => p.ProjeId);
            builder.HasIndex(p => p.OnaylayanId);
            builder.HasIndex(p => p.EnumProjeOnayDurumu);
            builder.HasIndex(p => p.EnumProjeOnayTuru);
            builder.HasIndex(p => p.OnayTarihi);
            builder.HasIndex(p => p.Durum);
        }
    }
}