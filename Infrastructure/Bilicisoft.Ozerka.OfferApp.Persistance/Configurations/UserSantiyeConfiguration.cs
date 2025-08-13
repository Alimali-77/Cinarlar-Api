using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class UserSantiyeConfiguration : IEntityTypeConfiguration<UserSantiye>
    {
        public void Configure(EntityTypeBuilder<UserSantiye> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("UserSantiyes");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Santiye)
                .WithMany(t => t.UserSantiyes)
                .HasForeignKey(d => d.SantiyeId).OnDelete(DeleteBehavior.Restrict).OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.User)
                .WithMany(t => t.UserSantiyes)
                .HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.Restrict).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
