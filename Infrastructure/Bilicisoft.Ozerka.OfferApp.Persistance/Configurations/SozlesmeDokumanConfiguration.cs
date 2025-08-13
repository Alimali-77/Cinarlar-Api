using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class SozlesmeDokumanConfiguration : IEntityTypeConfiguration<SozlesmeDokuman>
    {
        public void Configure(EntityTypeBuilder<SozlesmeDokuman> builder)
        {
            builder.HasKey(s => s.Id);
            builder.ToTable("SozlesmeDokumans");

            builder.HasOne(s => s.Sozlesme)
                .WithMany(sz => sz.SozlesmeDokumans)
                .HasForeignKey(s => s.SozlesmeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Dokuman)
                .WithMany(d => d.SozlesmeDokumans)
                .HasForeignKey(s => s.DokumanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
