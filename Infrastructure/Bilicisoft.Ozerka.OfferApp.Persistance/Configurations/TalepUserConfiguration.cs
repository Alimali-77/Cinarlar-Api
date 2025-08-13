using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepUserConfiguration : IEntityTypeConfiguration<TalepUser>
    {
        public void Configure(EntityTypeBuilder<TalepUser> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepUsers");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.User)
                .WithMany(t => t.TalepUsers)
                .HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Talep)
                .WithMany(t => t.TalepUsers)
                .HasForeignKey(d => d.TalepId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
