using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class MusteriYetkiliKisiConfiguration : IEntityTypeConfiguration<MusteriYetkiliKisi>
    {
        public void Configure(EntityTypeBuilder<MusteriYetkiliKisi> builder)
        {
            builder.HasKey(m => m.Id);
            builder.ToTable("MusteriYetkiliKisis");

            builder.HasOne(m => m.Musteri)
                .WithMany(m => m.MusteriYetkiliKisis)
                .HasForeignKey(m => m.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}