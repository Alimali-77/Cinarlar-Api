using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepTedarikciConfiguration : IEntityTypeConfiguration<TalepTedarikci>
    {
        public void Configure(EntityTypeBuilder<TalepTedarikci> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepTedarikcis");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Talep)
                .WithMany(t => t.TalepTedarikcis)
                .HasForeignKey(d => d.TalepId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Tedarikci)
               .WithMany(t => t.TalepTedarikcis)
               .HasForeignKey(d => d.TedarikciId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
