using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class ProjeDokumanConfiguration : IEntityTypeConfiguration<ProjeDokuman>
    {
        public void Configure(EntityTypeBuilder<ProjeDokuman> builder)
        {
            builder.HasKey(p => p.Id);
            builder.ToTable("ProjeDokumans");

            builder.HasOne(p => p.Proje)
                .WithMany(pr => pr.ProjeDokumans)
                .HasForeignKey(p => p.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Dokuman)
                .WithMany(d => d.ProjeDokumans)
                .HasForeignKey(p => p.DokumanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}