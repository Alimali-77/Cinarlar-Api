using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TedarikciSubeConfiguration : IEntityTypeConfiguration<TedarikciSube>
    {
        public void Configure(EntityTypeBuilder<TedarikciSube> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TedarikciSubes");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Tedarikci)
                .WithMany(t => t.TedarikciSubes)
                .HasForeignKey(d => d.TedarikciId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
