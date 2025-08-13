using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class SantiyeConfiguration : IEntityTypeConfiguration<Santiye>
    {
        public void Configure(EntityTypeBuilder<Santiye> builder)
        {
            builder.HasKey(b => b.Id);

            //builder.Property(b => b.TcNo).IsRequired().HasMaxLength(11);

            builder.ToTable("Santiyes");

            //builder.Property(b => b.Id).HasColumnName("Id");

            builder.HasOne(t => t.User)
                .WithMany(t => t.Santiyes)
                .HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<Student>()
            //.HasOptional<Standard>(s => s.Standard)
            //.WithMany()
            //.WillCascadeOnDelete(false);
        }
    }
}
