// File: Bilicisoft.Ozerka.OfferApp.Persistance/Configurations/TedarikciConfiguration.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TedarikciConfiguration : IEntityTypeConfiguration<Tedarikci>
    {
        public void Configure(EntityTypeBuilder<Tedarikci> builder)
        {
            builder.ToTable("Tedarikcis");

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.TedarikciGuid)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Unvan)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(x => x.Ad)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Kod)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Telefon)
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasMaxLength(200);

            builder.Property(x => x.Adres)
                .HasMaxLength(500);

            builder.Property(x => x.MerkezIl)
                .HasMaxLength(100);

            builder.Property(x => x.VergiDaire)
                .HasMaxLength(200);

            builder.Property(x => x.VergiNumara)
                .HasMaxLength(50);

            builder.Property(x => x.Aciklama)
                .HasMaxLength(1000);

            builder.Property(x => x.Iban)
                .HasMaxLength(50);

            // Relationships
            builder.HasMany(x => x.TedarikciDokumans)
                .WithOne(x => x.Tedarikci)
                .HasForeignKey(x => x.TedarikciId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.TedarikciKategoris)
                .WithOne(x => x.Tedarikci)
                .HasForeignKey(x => x.TedarikciId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.TedarikciSubes)
                .WithOne(x => x.Tedarikci)
                .HasForeignKey(x => x.TedarikciId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.TedarikciKisis)
                .WithOne(x => x.Tedarikci)
                .HasForeignKey(x => x.TedarikciId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.TalepTedarikcis)
                .WithOne(x => x.Tedarikci)
                .HasForeignKey(x => x.TedarikciId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.TalepTeklifs)
                .WithOne(x => x.Tedarikci)
                .HasForeignKey(x => x.TedarikciId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.SirketTedarikcis)
                .WithOne(x => x.Tedarikci)
                .HasForeignKey(x => x.TedarikciId)
                .OnDelete(DeleteBehavior.Cascade);

            // NEW: AltYukleniciSozlesme relationship
            builder.HasMany(x => x.AltYukleniciSozlesmes)
                .WithOne(x => x.Tedarikci)
                .HasForeignKey(x => x.TedarikciId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.TedarikciGuid)
                .IsUnique();
            builder.HasIndex(x => x.Kod)
                .IsUnique();
            builder.HasIndex(x => x.Unvan);
            builder.HasIndex(x => x.Ad);
            builder.HasIndex(x => x.Email);
            builder.HasIndex(x => x.VergiNumara);
        }
    }
}