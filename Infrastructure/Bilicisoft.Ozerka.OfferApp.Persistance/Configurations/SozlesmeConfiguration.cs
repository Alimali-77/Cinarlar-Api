// File: Bilicisoft.Ozerka.OfferApp.Persistance/Configurations/SozlesmeConfiguration.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class SozlesmeConfiguration : IEntityTypeConfiguration<Sozlesme>
    {
        public void Configure(EntityTypeBuilder<Sozlesme> builder)
        {
            builder.ToTable("Sozlesmes");

            builder.HasKey(x => x.Id);

            // String Properties
            builder.Property(x => x.SozlesmeNumarasi)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.SozlesmeKonusu)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(x => x.IsverenTemsilcisi)
                .HasMaxLength(200);

            builder.Property(x => x.IsverenTemsilcisiTelefon)
                .HasMaxLength(50);

            builder.Property(x => x.Notlar)
                .HasMaxLength(2000);

            // Configure IsAktif with default value
            builder.Property(x => x.IsAktif)
                .HasDefaultValue(true);

            // Configure REQUIRED SirketId
            builder.Property(x => x.SirketId)
                .IsRequired();

            // Configure ALL decimal properties with precision
            builder.Property(x => x.SozlesmeBedeli)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(x => x.ZeyilnameDahilToplamSozlesmeBedeli)
                .HasColumnType("decimal(18,2)");

            // UPDATED: Percentage-based tax fields
            builder.Property(x => x.DamgaVergisiYuzde)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.KDVTevkifatiYuzde)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.StopajYuzde)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.KesinTeminatTutari)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.HakedisOdemeDovizKuru)
                .HasColumnType("decimal(18,4)")
                .HasDefaultValue(1);

            // Percentage fields
            builder.Property(x => x.AvansTutariYuzde)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.AvansKesintisiYuzde)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.IhzaratMiktariYuzde)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.AvansTeminatMektubuMiktari)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.KesinTeminatMektubuMiktari)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(x => x.NakitTeminatYuzde)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            // Integer fields with defaults
            builder.Property(x => x.IsinSuresiGun)
                .HasDefaultValue(1);

            builder.Property(x => x.AvansTeminatMektubuSuresiGun)
                .HasDefaultValue(0);

            builder.Property(x => x.KesinTeminatMektubuSuresiGun)
                .HasDefaultValue(0);

            builder.Property(x => x.KesinKabulSuresiGun)
                .HasDefaultValue(0);

            // Enum configurations
            builder.Property(x => x.EnumSozlesmeTuru)
                .HasConversion<byte>();

            builder.Property(x => x.EnumSozlesmeImzaDurumu)
                .HasConversion<byte>();

            builder.Property(x => x.EnumOdemeSekli)
                .HasConversion<byte>();

            builder.Property(x => x.EnumDovizTuru)
                .HasConversion<byte>()
                .HasDefaultValue(Domain.Enums.EnumDovizTuru.TRY);

            builder.Property(x => x.EnumAvansTeminatTuru)
                .HasConversion<byte>();

            builder.Property(x => x.EnumKesinTeminatTuru)
                .HasConversion<byte>();

            // Relationships
            builder.HasOne(x => x.Proje)
                .WithMany(x => x.Sozlesmes)
                .HasForeignKey(x => x.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            // UPDATED: Required relationship with Sirket
            builder.HasOne(x => x.Sirket)
                .WithMany(x => x.Sozlesmes)
                .HasForeignKey(x => x.SirketId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasMany(x => x.SozlesmeDokumans)
                .WithOne(x => x.Sozlesme)
                .HasForeignKey(x => x.SozlesmeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.AltYukleniciSozlesmes)
                .WithOne(x => x.Sozlesme)
                .HasForeignKey(x => x.SozlesmeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(x => x.SozlesmeNumarasi)
                .IsUnique();

            builder.HasIndex(x => x.ProjeId);
            builder.HasIndex(x => x.SirketId);
            builder.HasIndex(x => x.SozlesmeImzaTarihi);
            builder.HasIndex(x => x.SozlesmeBitisTarihi);
        }
    }
}