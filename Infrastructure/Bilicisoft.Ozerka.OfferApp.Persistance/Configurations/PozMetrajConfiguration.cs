// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Configurations\PozMetrajConfiguration.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class PozMetrajConfiguration : IEntityTypeConfiguration<PozMetraj>
    {
        public void Configure(EntityTypeBuilder<PozMetraj> builder)
        {
            // Table configuration
            builder.HasKey(p => p.Id);
            builder.ToTable("PozMetrajs");

            // NEW: Enum configuration with default value
            builder.Property(p => p.EnumPozMetrajTuru)
                .IsRequired()
                .HasDefaultValue(EnumPozMetrajTuru.YaklasikMaliyet);

            // Property configurations
            builder.Property(p => p.PozNo)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.ImalatinCinsi)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.Mahal)
                .HasMaxLength(200);

            // Decimal precision configurations
            builder.Property(p => p.Miktar)
                .IsRequired()
                .HasPrecision(18, 4);

            builder.Property(p => p.BirimFiyat)
                .IsRequired()
                .HasPrecision(18, 4);

            // Existing Satinalma columns
            builder.Property(p => p.SatinalmaIscilik)
                .HasPrecision(18, 4);

            builder.Property(p => p.SatinalmaNakliye)
                .HasPrecision(18, 4);

            builder.Property(p => p.SatinalmaMontaj)
                .HasPrecision(18, 4);

            builder.Property(p => p.SatinalmaToplamFiyat)
                .HasPrecision(18, 4);

            // Teknik Ofis columns
            builder.Property(p => p.IscilikNakliyeMontaj)
                .HasPrecision(18, 4);

            builder.Property(p => p.Malzeme)
                .HasPrecision(18, 4);

            builder.Property(p => p.SecilenFiyat)
                .HasPrecision(18, 4);

            builder.Property(p => p.MuteahhitKari)
                .HasPrecision(18, 4);

            // UPDATED: Separate cost fields - NO ToplamTutar!
            builder.Property(p => p.ToplamYaklasikMaliyet)
                .HasPrecision(18, 4);

            builder.Property(p => p.ToplamHamMaliyet)
                .HasPrecision(18, 4);

            builder.Property(p => p.ToplamHamMaliyetWithKar)
                .HasPrecision(18, 4);

            // REMOVED: ToplamTutar configuration

            // Default values
            builder.Property(p => p.IsElleGiris)
                .HasDefaultValue(false);

            builder.Property(p => p.IsSatinalmaGonderildi)
                .HasDefaultValue(false);

            // Relationship configurations
            builder.HasOne(p => p.YaklasikMaliyet)
                .WithMany(y => y.PozMetrajs)
                .HasForeignKey(p => p.YaklasikMaliyetId)
                .OnDelete(DeleteBehavior.Restrict);

            // NEW: AltYukleniciSozlesme relationship
            builder.HasOne(p => p.AltYukleniciSozlesme)
                .WithMany(a => a.PozMetrajs)
                .HasForeignKey(p => p.AltYukleniciSozlesmeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Poz)
                .WithMany(p => p.PozMetrajs)
                .HasForeignKey(p => p.PozId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Talep)
                .WithMany()
                .HasForeignKey(p => p.TalepId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.IsGrubu)
                .WithMany()
                .HasForeignKey(p => p.IsGrubuId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.PozMetrajHesaplamalari)
                .WithOne(h => h.PozMetraj)
                .HasForeignKey(h => h.PozMetrajId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for better performance
            builder.HasIndex(p => p.EnumPozMetrajTuru)
                .HasDatabaseName("IX_PozMetraj_EnumPozMetrajTuru");

            builder.HasIndex(p => p.YaklasikMaliyetId)
                .HasDatabaseName("IX_PozMetraj_YaklasikMaliyetId");

            // NEW: AltYukleniciSozlesme index
            builder.HasIndex(p => p.AltYukleniciSozlesmeId)
                .HasDatabaseName("IX_PozMetraj_AltYukleniciSozlesmeId");

            builder.HasIndex(p => p.PozId)
                .HasDatabaseName("IX_PozMetraj_PozId");

            builder.HasIndex(p => p.IsGrubuId)
                .HasDatabaseName("IX_PozMetraj_IsGrubuId");

            builder.HasIndex(p => p.TalepId)
                .HasDatabaseName("IX_PozMetraj_TalepId");

            builder.HasIndex(p => new { p.YaklasikMaliyetId, p.IsGrubuId })
                .HasDatabaseName("IX_PozMetraj_YaklasikMaliyet_IsGrubu");

            // NEW: AltYukleniciSozlesme composite indexes
            builder.HasIndex(p => new { p.AltYukleniciSozlesmeId, p.IsGrubuId })
                .HasDatabaseName("IX_PozMetraj_AltYukleniciSozlesme_IsGrubu");

            builder.HasIndex(p => new { p.EnumPozMetrajTuru, p.YaklasikMaliyetId, p.Durum })
                .HasDatabaseName("IX_PozMetraj_Type_YaklasikMaliyet_Durum");

            builder.HasIndex(p => new { p.EnumPozMetrajTuru, p.AltYukleniciSozlesmeId, p.Durum })
                .HasDatabaseName("IX_PozMetraj_Type_AltYukleniciSozlesme_Durum");

            builder.HasIndex(p => new { p.IsGrubuId, p.Durum })
                .HasDatabaseName("IX_PozMetraj_IsGrubu_Durum");

            builder.HasIndex(p => p.PozNo)
                .HasDatabaseName("IX_PozMetraj_PozNo");

            builder.HasIndex(p => p.IsSatinalmaGonderildi)
                .HasDatabaseName("IX_PozMetraj_IsSatinalmaGonderildi");

            // Check constraints - UPDATED for nullable YaklasikMaliyetId
            builder.HasCheckConstraint("CK_PozMetraj_Miktar_Positive", "[Miktar] > 0");
            builder.HasCheckConstraint("CK_PozMetraj_BirimFiyat_NonNegative", "[BirimFiyat] >= 0");

            // NEW: Constraint to ensure exactly one parent ID is set based on type
            builder.HasCheckConstraint("CK_PozMetraj_ParentId_Logic",
                "([EnumPozMetrajTuru] = 1 AND [YaklasikMaliyetId] IS NOT NULL AND [AltYukleniciSozlesmeId] IS NULL) OR " +
                "([EnumPozMetrajTuru] = 2 AND [AltYukleniciSozlesmeId] IS NOT NULL AND [YaklasikMaliyetId] IS NULL)");
        }
    }
}