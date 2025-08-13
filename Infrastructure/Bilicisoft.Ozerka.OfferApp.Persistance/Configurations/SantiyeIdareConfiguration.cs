using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class SantiyeIdareConfiguration : IEntityTypeConfiguration<SantiyeIdare>
    {
        public void Configure(EntityTypeBuilder<SantiyeIdare> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("SantiyeIdares");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Santiye)
                .WithMany(t => t.SantiyeIdares)
                .HasForeignKey(d => d.SantiyeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Idare)
                .WithMany(t => t.SantiyeIdares)
                .HasForeignKey(d => d.IdareId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
