using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepMalzemeConfiguration : IEntityTypeConfiguration<TalepMalzeme>
    {
        public void Configure(EntityTypeBuilder<TalepMalzeme> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepMalzemes");

            //builder.Property(b => b.Id).HasColumnName("Id");

            //builder
            //.Property(p => p.Miktar)
            //.HasPrecision(10, 2); // DECIMAL(10, 2) gibi bir hassasiyet belirleme

            builder.HasOne(t => t.Talep)
                .WithMany(t => t.TalepMalzemes)
                .HasForeignKey(d => d.TalepId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Malzeme)
               .WithMany(t => t.TalepMalzemes)
               .HasForeignKey(d => d.MalzemeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.User)
               .WithMany(t => t.TalepMalzemes)
               .HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
