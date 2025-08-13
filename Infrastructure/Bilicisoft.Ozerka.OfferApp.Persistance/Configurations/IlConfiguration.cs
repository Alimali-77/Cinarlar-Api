using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class IlConfiguration : IEntityTypeConfiguration<Il>
    {
        public void Configure(EntityTypeBuilder<Il> builder)
        {
            // Primary Key
            builder.HasKey(e => e.Id);

            // Table Name
            builder.ToTable("Ils");

            // Properties
            builder.Property(e => e.SehirName)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("SehirName");

            // Indexes
            builder.HasIndex(e => e.SehirName)
                .IsUnique()
                .HasDatabaseName("IX_Ils_SehirName");

            // Relationships
            builder.HasMany(e => e.Ilces)
                .WithOne(e => e.Sehir)
                .HasForeignKey(e => e.SehirId)
                .HasConstraintName("FK_Ilces_Ils_SehirId")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Musteris)
                .WithOne(e => e.IlNavigation)
                .HasForeignKey(e => e.IlId)
                .HasConstraintName("FK_Musteris_Ils_IlId")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}