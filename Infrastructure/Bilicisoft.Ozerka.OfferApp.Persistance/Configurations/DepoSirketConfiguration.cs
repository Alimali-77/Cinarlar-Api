using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class DepoSirketConfiguration : IEntityTypeConfiguration<DepoSirket>
    {
        public void Configure(EntityTypeBuilder<DepoSirket> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("DepoSirkets");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Depo)
                .WithMany(t => t.DepoSirkets)
                .HasForeignKey(d => d.DepoId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Sirket)
                .WithMany(t => t.DepoSirkets)
                .HasForeignKey(d => d.SirketId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
