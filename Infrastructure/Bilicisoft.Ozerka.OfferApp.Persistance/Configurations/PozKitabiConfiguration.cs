using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class PozKitabiConfiguration : IEntityTypeConfiguration<PozKitabi>
    {
        public void Configure(EntityTypeBuilder<PozKitabi> builder)
        {
            builder.HasKey(p => p.Id);
            builder.ToTable("PozKitabis");
        }
    }
}