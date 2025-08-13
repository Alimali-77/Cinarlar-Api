using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepGiderConfiguration : IEntityTypeConfiguration<TalepGider>
    {
        public void Configure(EntityTypeBuilder<TalepGider> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepGiders");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Talep)
                .WithMany(t => t.TalepGiders)
                .HasForeignKey(d => d.TalepId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
