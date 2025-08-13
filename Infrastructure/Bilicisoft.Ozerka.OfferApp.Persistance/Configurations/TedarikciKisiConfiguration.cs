using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TedarikciKisiConfiguration : IEntityTypeConfiguration<TedarikciKisi>
    {
        public void Configure(EntityTypeBuilder<TedarikciKisi> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TedarikciKisis");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Tedarikci)
                .WithMany(t => t.TedarikciKisis)
                .HasForeignKey(d => d.TedarikciId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.TedarikciSube)
                .WithMany(t => t.TedarikciKisis)
                .HasForeignKey(d => d.TedarikciSubeId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
