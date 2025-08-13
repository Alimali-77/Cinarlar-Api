// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Configurations\PozMetrajHesaplamaConfiguration.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class PozMetrajHesaplamaConfiguration : IEntityTypeConfiguration<PozMetrajHesaplama>
    {
        public void Configure(EntityTypeBuilder<PozMetrajHesaplama> builder)
        {
            // Table configuration
            builder.HasKey(p => p.Id);
            builder.ToTable("PozMetrajHesaplamalari");

            // Property configurations
            builder.Property(p => p.Aciklama)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.Adet)
                .IsRequired()
                .HasPrecision(18, 4);

            builder.Property(p => p.Boy)
                .IsRequired()
                .HasPrecision(18, 4);

            builder.Property(p => p.En)
                .IsRequired()
                .HasPrecision(18, 4);

            builder.Property(p => p.Yukseklik)
                .IsRequired()
                .HasPrecision(18, 4);

            builder.Property(p => p.Azi)
                .IsRequired()
                .HasPrecision(18, 8); // Higher precision for calculated values

            builder.Property(p => p.IsMinha)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(p => p.Sira)
                .IsRequired()
                .HasDefaultValue(1);

            // Relationship configuration
            builder.HasOne(p => p.PozMetraj)
                .WithMany(pm => pm.PozMetrajHesaplamalari)
                .HasForeignKey(p => p.PozMetrajId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete when PozMetraj is deleted

            // Indexes for performance
            builder.HasIndex(p => p.PozMetrajId)
                .HasDatabaseName("IX_PozMetrajHesaplama_PozMetrajId");

            builder.HasIndex(p => new { p.PozMetrajId, p.Sira })
                .HasDatabaseName("IX_PozMetrajHesaplama_PozMetrajId_Sira");

            builder.HasIndex(p => new { p.PozMetrajId, p.Durum })
                .HasDatabaseName("IX_PozMetrajHesaplama_PozMetrajId_Durum");

            // Check constraints
            builder.HasCheckConstraint("CK_PozMetrajHesaplama_Adet_Positive", "[Adet] > 0");
            builder.HasCheckConstraint("CK_PozMetrajHesaplama_Boy_Positive", "[Boy] > 0");
            builder.HasCheckConstraint("CK_PozMetrajHesaplama_En_Positive", "[En] > 0");
            builder.HasCheckConstraint("CK_PozMetrajHesaplama_Yukseklik_Positive", "[Yukseklik] > 0");
            builder.HasCheckConstraint("CK_PozMetrajHesaplama_Sira_Positive", "[Sira] > 0");
        }
    }
}