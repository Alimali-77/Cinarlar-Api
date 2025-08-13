// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Configurations\AltYukleniciSozlesmeConfiguration.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class AltYukleniciSozlesmeConfiguration : IEntityTypeConfiguration<AltYukleniciSozlesme>
    {
        public void Configure(EntityTypeBuilder<AltYukleniciSozlesme> builder)
        {
            builder.ToTable("AltYukleniciSozlesmes");

            builder.HasKey(x => x.Id);

            // String Properties
            builder.Property(x => x.SozlesmeNumarasi)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.SozlesmeKonusu)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(x => x.Notlar)
                .HasMaxLength(2000);

            // Configure IsAktif with default value
            builder.Property(x => x.IsAktif)
                .HasDefaultValue(true);

            // Configure ALL decimal properties with precision
            builder.Property(x => x.SozlesmeBedeli)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.AvansTutariYuzde)
                .HasColumnType("decimal(5,2)");

            builder.Property(x => x.AvansKesintisiYuzde)
                .HasColumnType("decimal(5,2)");

            builder.Property(x => x.KesinTeminatTutari)
                .HasColumnType("decimal(18,2)");

            // Configure EnumDovizTuru with default value
            builder.Property(x => x.EnumDovizTuru)
                .HasDefaultValue(EnumDovizTuru.TRY);

            // Relationships
            builder.HasOne(x => x.Sozlesme)
                .WithMany(x => x.AltYukleniciSozlesmes)
                .HasForeignKey(x => x.SozlesmeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Tedarikci)
                .WithMany(x => x.AltYukleniciSozlesmes)
                .HasForeignKey(x => x.TedarikciId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.AltYukleniciPozAtamas)
                .WithOne(x => x.AltYukleniciSozlesme)
                .HasForeignKey(x => x.AltYukleniciSozlesmeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.PozMetrajs)
                .WithOne(p => p.AltYukleniciSozlesme)
                .HasForeignKey(p => p.AltYukleniciSozlesmeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.SozlesmeId);
            builder.HasIndex(x => x.TedarikciId);
            builder.HasIndex(x => x.SozlesmeNumarasi)
                .IsUnique();
        }
    }
}