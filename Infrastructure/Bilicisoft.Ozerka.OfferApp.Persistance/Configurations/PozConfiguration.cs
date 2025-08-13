using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class PozConfiguration : IEntityTypeConfiguration<Poz>
    {
        public void Configure(EntityTypeBuilder<Poz> builder)
        {
            builder.HasKey(p => p.Id);
            builder.ToTable("Pozs");

            builder.HasOne(p => p.PozKitabi)
                .WithMany(pk => pk.Pozs)
                .HasForeignKey(p => p.PozKitabiId)
                .OnDelete(DeleteBehavior.Restrict);

            // IsGrubu relationship - optional
            builder.HasOne(p => p.IsGrubu)
                .WithMany(i => i.Pozs)
                .HasForeignKey(p => p.IsGrubuId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false); // IsGrubu is optional

            // Index for better performance
            builder.HasIndex(p => p.IsGrubuId)
                .HasDatabaseName("IX_Poz_IsGrubu");
        }
    }
}