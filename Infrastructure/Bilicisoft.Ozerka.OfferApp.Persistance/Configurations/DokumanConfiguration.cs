using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class DokumanConfiguration : IEntityTypeConfiguration<Dokuman>
    {
        public void Configure(EntityTypeBuilder<Dokuman> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("Dokumans");

            //builder.Property(b => b.Id).HasColumnName("Id");
        }
    }
}
