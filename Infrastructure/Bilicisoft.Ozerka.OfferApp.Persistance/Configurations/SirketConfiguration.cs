using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class SirketConfiguration : IEntityTypeConfiguration<Sirket>
    {
        public void Configure(EntityTypeBuilder<Sirket> builder)
        {
            builder.ToTable("Sirkets");

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Ad)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Kod)
                .HasMaxLength(50);

            builder.Property(x => x.KisAd)
                .HasMaxLength(100);

            builder.Property(x => x.Adres)
                .HasMaxLength(500);

            builder.Property(x => x.Telefon)
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasMaxLength(200);

            builder.Property(x => x.VergiNo)
                .HasMaxLength(50);

            builder.Property(x => x.VergiDaire)
                .HasMaxLength(200);

            builder.Property(x => x.MersisNo)
                .HasMaxLength(50);

            builder.Property(x => x.LogoUrl)
                .HasMaxLength(500);

            // Relationships
            builder.HasMany(x => x.DepoSirkets)
                .WithOne(x => x.Sirket)
                .HasForeignKey(x => x.SirketId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.SantiyeSirkets)
                .WithOne(x => x.Sirket)
                .HasForeignKey(x => x.SirketId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Taleps)
                .WithOne(x => x.Sirket)
                .HasForeignKey(x => x.SirketId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Malzemes)
                .WithOne(x => x.Sirket)
                .HasForeignKey(x => x.SirketId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.SirketTedarikcis)
                .WithOne(x => x.Sirket)
                .HasForeignKey(x => x.SirketId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Sozlesmes)
                .WithOne(x => x.Sirket)
                .HasForeignKey(x => x.SirketId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Projes)
                .WithOne(x => x.Sirket)
                .HasForeignKey(x => x.SirketId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.Ad);
            builder.HasIndex(x => x.Kod);
            builder.HasIndex(x => x.VergiNo);
        }
    }
}