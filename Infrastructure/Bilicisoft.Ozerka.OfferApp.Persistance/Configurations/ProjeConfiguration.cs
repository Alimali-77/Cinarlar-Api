using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class ProjeConfiguration : IEntityTypeConfiguration<Proje>
    {
        public void Configure(EntityTypeBuilder<Proje> builder)
        {
            builder.HasKey(p => p.Id);
            builder.ToTable("Projes");

            // Properties
            builder.Property(p => p.ProjeKod)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.ProjeAdi)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.KisaAd)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Notlar)
                .HasMaxLength(2000)
                .HasDefaultValue("");

            builder.Property(p => p.EnumProjeDurum)
                .IsRequired()
                .HasDefaultValue(EnumProjeDurum.Taslak);

            // Required foreign keys
            builder.Property(p => p.MusteriId)
                .IsRequired();

            builder.Property(p => p.SirketId)
                .IsRequired();

            // Optional foreign key
            builder.Property(p => p.SantiyeId)
                .IsRequired(false);

            // Relationships
            builder.HasOne(p => p.Musteri)
                .WithMany(m => m.Projes)
                .HasForeignKey(p => p.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Sirket)
                .WithMany(s => s.Projes)
                .HasForeignKey(p => p.SirketId)
                .OnDelete(DeleteBehavior.Restrict);

            // Optional Santiye relationship
            builder.HasOne(p => p.Santiye)
                .WithMany()
                .HasForeignKey(p => p.SantiyeId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            // IsGrubu relationship
            builder.HasMany(p => p.IsGrublari)
                .WithOne(i => i.Proje)
                .HasForeignKey(i => i.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProjeOnay relationship - FIXED: Use Restrict to prevent cascade delete conflicts
            builder.HasMany(p => p.ProjeOnays)
                .WithOne(po => po.Proje)
                .HasForeignKey(po => po.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProjeDokuman relationship
            builder.HasMany(p => p.ProjeDokumans)
                .WithOne(pd => pd.Proje)
                .HasForeignKey(pd => pd.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProjeYetkiliKisi relationship
            builder.HasMany(p => p.ProjeYetkiliKisis)
                .WithOne(pyk => pyk.Proje)
                .HasForeignKey(pyk => pyk.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            // YaklasikMaliyet relationship
            builder.HasMany(p => p.YaklasikMaliyets)
                .WithOne(ym => ym.Proje)
                .HasForeignKey(ym => ym.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sozlesme relationship
            builder.HasMany(p => p.Sozlesmes)
                .WithOne(s => s.Proje)
                .HasForeignKey(s => s.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ihale relationship
            builder.HasMany(p => p.Ihales)
                .WithOne(i => i.Proje)
                .HasForeignKey(i => i.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(p => p.ProjeKod).IsUnique();
            builder.HasIndex(p => p.KisaAd);
            builder.HasIndex(p => p.MusteriId);
            builder.HasIndex(p => p.SirketId);
            builder.HasIndex(p => p.SantiyeId);
            builder.HasIndex(p => p.EnumProjeDurum);
            builder.HasIndex(p => p.Durum);
        }
    }
}