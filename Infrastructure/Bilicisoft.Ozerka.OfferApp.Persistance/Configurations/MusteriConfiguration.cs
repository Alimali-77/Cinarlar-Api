using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class MusteriConfiguration : IEntityTypeConfiguration<Musteri>
    {
        public void Configure(EntityTypeBuilder<Musteri> builder)
        {
            // Primary Key
            builder.HasKey(m => m.Id);

            // Table Name
            builder.ToTable("Musteris");

            // Basic Properties
            builder.Property(m => m.Unvan)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnName("Unvan");

            builder.Property(m => m.KisaAd)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("KisaAd");

            builder.Property(m => m.VergiTCNo)
                .IsRequired(false) 
                .HasMaxLength(20)
                .HasColumnName("VergiTCNo");

            builder.Property(m => m.VergiDairesi)
                .IsRequired(false) 
                .HasMaxLength(100)
                .HasColumnName("VergiDairesi");

            builder.Property(m => m.WebAdres)
                .HasMaxLength(100)
                .HasColumnName("WebAdres");

            builder.Property(m => m.Telefon)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnName("Telefon");

            builder.Property(m => m.Email)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("Email");

            builder.Property(m => m.Ulke)
                .HasMaxLength(50)
                .HasDefaultValue("Türkiye")
                .HasColumnName("Ulke");

            builder.Property(m => m.Adres)
                .IsRequired()
                .HasMaxLength(250)
                .HasColumnName("Adres");

            builder.Property(m => m.GSMSirketi)
                .HasMaxLength(50)
                .HasColumnName("GSMSirketi");

            // Location Properties - For Turkey (Foreign Keys)
            builder.Property(m => m.IlId)
                .IsRequired(false)
                .HasColumnName("IlId");

            builder.Property(m => m.IlceId)
                .IsRequired(false)
                .HasColumnName("IlceId");

            // Location Properties - For Other Countries (Strings)
            builder.Property(m => m.Il)
                .HasMaxLength(50)
                .IsRequired(false)
                .HasColumnName("Il");

            builder.Property(m => m.Ilce)
                .HasMaxLength(50)
                .IsRequired(false)
                .HasColumnName("Ilce");

            // Enum Properties
            builder.Property(m => m.EnumMusteriTur)
                .IsRequired()
                .HasConversion<int>()
                .HasColumnName("EnumMusteriTur");

            // Boolean Properties
            builder.Property(m => m.IsTuzel)
                .IsRequired()
                .HasColumnName("IsTuzel");

            builder.Property(m => m.IsEpostaGonderim)
                .HasDefaultValue(false)
                .HasColumnName("IsEpostaGonderim");

            builder.Property(m => m.IsSmsGonderim)
                .HasDefaultValue(false)
                .HasColumnName("IsSmsGonderim");

            // Indexes
            builder.HasIndex(m => m.VergiTCNo)
                .IsUnique(false) // Changed to allow nulls
                .HasDatabaseName("IX_Musteris_VergiTCNo");

            builder.HasIndex(m => m.Email)
                .HasDatabaseName("IX_Musteris_Email");

            builder.HasIndex(m => m.IlId)
                .HasDatabaseName("IX_Musteris_IlId");

            builder.HasIndex(m => m.IlceId)
                .HasDatabaseName("IX_Musteris_IlceId");

            // Foreign Key Relationships
            builder.HasOne(m => m.IlNavigation)
                .WithMany(i => i.Musteris)
                .HasForeignKey(m => m.IlId)
                .HasConstraintName("FK_Musteris_Ils_IlId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(m => m.IlceNavigation)
                .WithMany(i => i.Musteris)
                .HasForeignKey(m => m.IlceId)
                .HasConstraintName("FK_Musteris_Ilces_IlceId")
                .OnDelete(DeleteBehavior.Restrict);

            // One-to-Many Relationships
            builder.HasMany(m => m.MusteriYetkiliKisis)
                .WithOne(y => y.Musteri)
                .HasForeignKey(y => y.MusteriId)
                .HasConstraintName("FK_MusteriYetkiliKisis_Musteris_MusteriId")
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(m => m.Projes)
                .WithOne(p => p.Musteri)
                .HasForeignKey(p => p.MusteriId)
                .HasConstraintName("FK_Projes_Musteris_MusteriId")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}