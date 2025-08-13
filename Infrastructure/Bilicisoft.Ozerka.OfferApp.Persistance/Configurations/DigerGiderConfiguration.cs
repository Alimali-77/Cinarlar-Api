using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class DigerGiderConfiguration : IEntityTypeConfiguration<DigerGider>
    {
        public void Configure(EntityTypeBuilder<DigerGider> builder)
        {
            builder.HasKey(d => d.Id);
            builder.ToTable("DigerGiders");

            builder.HasOne(d => d.YaklasikMaliyet)
                .WithMany(y => y.DigerGiders)
                .HasForeignKey(d => d.YaklasikMaliyetId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}