using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class TalepConfiguration : IEntityTypeConfiguration<Talep>
    {
        public void Configure(EntityTypeBuilder<Talep> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("Taleps");

            //builder.Property(b => b.Id).HasColumnName("Id");

            //builder.Property(b => b.TalepNo)
            //    .HasDefaultValueSql("NEXT VALUE FOR TalepNo");
            ////.HasDefaultValueSql<long>("10000");
            ///
            //builder.Property(p => p.TalepNo)
            //    .ValueGeneratedOnAdd();

            //builder
            //.HasKey(a => new { a.Id, a.TalepNo });

            builder.HasOne(t => t.Santiye)
                .WithMany(t => t.Taleps)
                .HasForeignKey(d => d.SantiyeId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Depo)
                .WithMany(t => t.Taleps)
                .HasForeignKey(d => d.DepoId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Sirket)
                .WithMany(t => t.Taleps)
                .HasForeignKey(d => d.SirketId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Talep1)
                .WithMany(t => t.Taleps)
                .HasForeignKey(d => d.UstTalepId)
                //.HasPrincipalKey(e => new { e.Id, e.TalepNo })
                .OnDelete(DeleteBehavior.Restrict);

            //builder
            //    .HasMany(t => t.Taleps)
            //    .WithOne()
            //    .HasPrincipalKey(u => u.TalepNo);
            // .HasPrincipalKey(e => new { e.Id, e.TalepNo });//.OnDelete(DeleteBehavior.);
        }
    }
}
