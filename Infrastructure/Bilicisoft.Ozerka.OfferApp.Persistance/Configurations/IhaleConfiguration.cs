// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Configurations\IhaleConfiguration.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class IhaleConfiguration : IEntityTypeConfiguration<Ihale>
    {
        public void Configure(EntityTypeBuilder<Ihale> builder)
        {
            builder.HasKey(i => i.Id);
            builder.ToTable("Ihales");

            // Basic string properties
            builder.Property(i => i.IhaleKayitNo)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(i => i.IsinAdi)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(i => i.IsinNiteligi)
                .HasMaxLength(2000);

            builder.Property(i => i.IsinYeri)
                .HasMaxLength(2000);

            builder.Property(i => i.IhaleyiYapanIdare)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(i => i.CalisilmayanDonemAraligi)
                .HasMaxLength(500);

            builder.Property(i => i.BenzerIsGrubu)
                .HasMaxLength(100);

            builder.Property(i => i.YillikOdenekDilimleri)
                .HasMaxLength(2000);

            builder.Property(i => i.Notlar)
                .HasMaxLength(2000);

            // Date properties
            builder.Property(i => i.IhaleTarihi)
                .IsRequired()
                .HasColumnType("datetime2");

            // Decimal properties with precision
            builder.Property(i => i.ItirazSikayetBedeli)
                .HasColumnType("decimal(18,2)");

            builder.Property(i => i.ToplamInsaatAlaniM2)
                .HasColumnType("decimal(18,2)");

            builder.Property(i => i.Kur)
                .IsRequired()
                .HasColumnType("decimal(10,4)")
                .HasDefaultValue(1.0M);

            builder.Property(i => i.IsDeneyimOrani)
                .IsRequired()
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(100.0M);

            builder.Property(i => i.AvanYuzdesi)
                .HasColumnType("decimal(5,2)");

            // Enum properties
            builder.Property(i => i.EnumSozlesmeTuru)
                .IsRequired()
                .HasConversion<byte>();

            builder.Property(i => i.EnumDovizTuru)
                .IsRequired()
                .HasConversion<byte>()
                .HasDefaultValue(EnumDovizTuru.TRY);

            builder.Property(i => i.EnumAvansDurumu)
                .IsRequired()
                .HasConversion<byte>();

            builder.Property(i => i.EnumFiyatFarki)
                .IsRequired()
                .HasConversion<byte>();

            builder.Property(i => i.EnumOrtakDurumu)
                .IsRequired()
                .HasConversion<byte>();

            // Foreign key
            builder.Property(i => i.ProjeId)
                .IsRequired();

            // Relationships
            builder.HasOne(i => i.Proje)
                .WithMany()
                .HasForeignKey(i => i.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(i => i.IhaleDokumans)
                .WithOne(d => d.Ihale)
                .HasForeignKey(d => d.IhaleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for performance
            builder.HasIndex(i => i.ProjeId)
                .HasDatabaseName("IX_Ihales_ProjeId");

            builder.HasIndex(i => i.IhaleKayitNo)
                .HasDatabaseName("IX_Ihales_IhaleKayitNo");

            builder.HasIndex(i => i.IhaleTarihi)
                .HasDatabaseName("IX_Ihales_IhaleTarihi");

            builder.HasIndex(i => new { i.ProjeId, i.IhaleTarihi })
                .HasDatabaseName("IX_Ihales_ProjeId_IhaleTarihi");

            builder.HasIndex(i => i.Durum)
                .HasDatabaseName("IX_Ihales_Durum");

            builder.HasIndex(i => i.EnumDovizTuru)
                .HasDatabaseName("IX_Ihales_EnumDovizTuru");

            // Base entity configuration
            builder.Property(i => i.EklemeTarih)
                .IsRequired()
                .HasColumnType("datetime2")
                .HasDefaultValueSql("GETDATE()");

            builder.Property(i => i.GuncellemeTarih)
                .HasColumnType("datetime2");

            builder.Property(i => i.Durum)
                .IsRequired()
                .HasConversion<byte>()
                .HasDefaultValue(CommonStatus.Active);
        }
    }
}