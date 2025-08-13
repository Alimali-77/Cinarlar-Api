using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class ProjeYetkiliKisiConfiguration : IEntityTypeConfiguration<ProjeYetkiliKisi>
    {
        public void Configure(EntityTypeBuilder<ProjeYetkiliKisi> builder)
        {
            builder.HasKey(p => p.Id);
            builder.ToTable("ProjeYetkiliKisis");

            builder.HasOne(p => p.Proje)
                .WithMany(pr => pr.ProjeYetkiliKisis)
                .HasForeignKey(p => p.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}