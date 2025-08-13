using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepDetayConfiguration : IEntityTypeConfiguration<TalepDetay>
    {
        public void Configure(EntityTypeBuilder<TalepDetay> builder)
        {

            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepDetays");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Talep)
                .WithMany(t => t.TalepDetays)
                .HasForeignKey(d => d.TalepId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
