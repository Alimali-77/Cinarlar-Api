using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class UserNotConfiguration : IEntityTypeConfiguration<UserNot>
    {
        public void Configure(EntityTypeBuilder<UserNot> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("UserNots");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.User)
                .WithMany(t => t.UserNots)
                .HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
