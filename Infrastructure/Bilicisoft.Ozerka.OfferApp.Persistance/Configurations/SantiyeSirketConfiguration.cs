using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class SantiyeSirketConfiguration : IEntityTypeConfiguration<SantiyeSirket>
    {
        public void Configure(EntityTypeBuilder<SantiyeSirket> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("SantiyeSirkets");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Santiye)
                .WithMany(t => t.SantiyeSirkets)
                .HasForeignKey(d => d.SantiyeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Sirket)
                .WithMany(t => t.SantiyeSirkets)
                .HasForeignKey(d => d.SirketId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
