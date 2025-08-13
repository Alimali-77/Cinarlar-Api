using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class YaklasikMaliyetConfiguration : IEntityTypeConfiguration<YaklasikMaliyet>
    {
        public void Configure(EntityTypeBuilder<YaklasikMaliyet> builder)
        {
            builder.HasKey(y => y.Id);
            builder.ToTable("YaklasikMaliyets");

            builder.HasOne(y => y.Proje)
                .WithMany(p => p.YaklasikMaliyets)
                .HasForeignKey(y => y.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Index for better performance
            builder.HasIndex(y => y.ProjeId)
                .HasDatabaseName("IX_YaklasikMaliyet_Proje");
        }
    }
}