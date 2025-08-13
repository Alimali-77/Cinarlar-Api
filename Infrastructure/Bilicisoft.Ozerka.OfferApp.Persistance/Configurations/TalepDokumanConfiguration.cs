using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepDokumanConfiguration : IEntityTypeConfiguration<TalepDokuman>
    {
        public void Configure(EntityTypeBuilder<TalepDokuman> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepDokumans");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.Talep)
                .WithMany(t => t.TalepDokumans)
                .HasForeignKey(d => d.TalepId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Dokuman)
                .WithMany(t => t.TalepDokumans)
                .HasForeignKey(d => d.DokumanId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
