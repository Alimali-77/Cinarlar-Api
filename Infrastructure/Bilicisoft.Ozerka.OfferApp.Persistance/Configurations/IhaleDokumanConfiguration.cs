using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class IhaleDokumanConfiguration : IEntityTypeConfiguration<IhaleDokuman>
    {
        public void Configure(EntityTypeBuilder<IhaleDokuman> builder)
        {
            builder.HasKey(i => i.Id);
            builder.ToTable("IhaleDokumans");

            builder.HasOne(i => i.Ihale)
                .WithMany(ih => ih.IhaleDokumans)
                .HasForeignKey(i => i.IhaleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Dokuman)
                .WithMany(d => d.IhaleDokumans)
                .HasForeignKey(i => i.DokumanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}