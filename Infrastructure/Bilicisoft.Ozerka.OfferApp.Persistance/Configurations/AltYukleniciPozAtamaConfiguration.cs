// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Configurations\AltYukleniciPozAtamaConfiguration.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class AltYukleniciPozAtamaConfiguration : IEntityTypeConfiguration<AltYukleniciPozAtama>
    {
        public void Configure(EntityTypeBuilder<AltYukleniciPozAtama> builder)
        {
            builder.HasKey(a => a.Id);
            builder.ToTable("AltYukleniciPozAtamas");

            // Configure decimal properties
            builder.Property(a => a.BirimFiyat)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(a => a.Miktar)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(a => a.ToplamTutar)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(a => a.OriginalBirimFiyat)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(a => a.OriginalMiktar)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(a => a.KalanMiktar)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            // Configure string properties
            builder.Property(a => a.Notlar)
                .HasMaxLength(1000)
                .IsRequired()
                .HasDefaultValue("");

            // Configure datetime properties
            builder.Property(a => a.AtamaTarihi)
                .IsRequired();

            // Configure relationships
            builder.HasOne(a => a.AltYukleniciSozlesme)
                .WithMany(s => s.AltYukleniciPozAtamas)
                .HasForeignKey(a => a.AltYukleniciSozlesmeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.PozMetraj)
                .WithMany()
                .HasForeignKey(a => a.PozMetrajId)
                .OnDelete(DeleteBehavior.Restrict);

            // IsGrubu relationship - optional
            builder.HasOne(a => a.IsGrubu)
                .WithMany()
                .HasForeignKey(a => a.IsGrubuId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // Indexes for better performance
            builder.HasIndex(a => a.IsGrubuId)
                .HasDatabaseName("IX_AltYukleniciPozAtama_IsGrubu");

            builder.HasIndex(a => new { a.AltYukleniciSozlesmeId, a.IsGrubuId })
                .HasDatabaseName("IX_AltYukleniciPozAtama_Sozlesme_IsGrubu");

            builder.HasIndex(a => new { a.AltYukleniciSozlesmeId, a.PozMetrajId })
                .HasDatabaseName("IX_AltYukleniciPozAtama_Sozlesme_PozMetraj");

            builder.HasIndex(a => a.PozMetrajId)
                .HasDatabaseName("IX_AltYukleniciPozAtama_PozMetraj");

            builder.HasIndex(a => a.AtamaTarihi)
                .HasDatabaseName("IX_AltYukleniciPozAtama_AtamaTarihi");
        }
    }
}