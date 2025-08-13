using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepTeklifDokumanConfiguration : IEntityTypeConfiguration<TalepTeklifDokuman>
    {
        public void Configure(EntityTypeBuilder<TalepTeklifDokuman> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("TalepTeklifDokumans");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.TalepTeklif)
                .WithMany(t => t.TalepTeklifDokumans)
                .HasForeignKey(d => d.TalepTeklifId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Dokuman)
                .WithMany(t => t.TalepTeklifDokumans)
                .HasForeignKey(d => d.DokumanId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
