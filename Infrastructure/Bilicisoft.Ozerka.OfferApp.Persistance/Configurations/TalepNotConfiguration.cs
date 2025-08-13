using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepNotConfiguration : IEntityTypeConfiguration<TalepNot>
    {
        public void Configure(EntityTypeBuilder<TalepNot> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepNots");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Talep)
                .WithMany(t => t.TalepNots)
                .HasForeignKey(d => d.TalepId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
