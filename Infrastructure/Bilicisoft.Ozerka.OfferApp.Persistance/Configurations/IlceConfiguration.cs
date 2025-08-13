using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class IlceConfiguration : IEntityTypeConfiguration<Ilce>
    {
        public void Configure(EntityTypeBuilder<Ilce> builder)
        {
            // Primary Key
            builder.HasKey(e => e.Id);

            // Table Name
            builder.ToTable("Ilces");

            // Properties
            builder.Property(e => e.IlceName)
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnName("IlceName");

            builder.Property(e => e.SehirId)
                .IsRequired()
                .HasColumnName("SehirId");

            // Indexes
            builder.HasIndex(e => e.SehirId)
                .HasDatabaseName("IX_Ilces_SehirId");

            builder.HasIndex(e => new { e.SehirId, e.IlceName })
                .IsUnique()
                .HasDatabaseName("IX_Ilces_SehirId_IlceName");

            // Relationships
            builder.HasOne(e => e.Sehir)
                .WithMany(e => e.Ilces)
                .HasForeignKey(e => e.SehirId)
                .HasConstraintName("FK_Ilces_Ils_SehirId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Musteris)
                .WithOne(e => e.IlceNavigation)
                .HasForeignKey(e => e.IlceId)
                .HasConstraintName("FK_Musteris_Ilces_IlceId")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}