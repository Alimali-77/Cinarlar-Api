using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Configurations
{
    public class IsGrubuConfiguration : IEntityTypeConfiguration<IsGrubu>
    {
        public void Configure(EntityTypeBuilder<IsGrubu> builder)
        {
            builder.HasKey(i => i.Id);
            builder.ToTable("IsGrublari");

            // Properties
            builder.Property(i => i.Ad)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(i => i.Kod)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(i => i.Aciklama)
                .HasMaxLength(500);

            builder.Property(i => i.FullPath)
                .HasMaxLength(500);

            // ParentId is nullable
            builder.Property(i => i.ParentId)
                .IsRequired(false);

            // Relationships
            builder.HasOne(i => i.Proje)
                .WithMany(p => p.IsGrublari)
                .HasForeignKey(i => i.ProjeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Parent)
                .WithMany(p => p.Children)
                .HasForeignKey(i => i.ParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false); // Parent is optional

            // Indexes
            builder.HasIndex(i => new { i.ProjeId, i.Kod })
                .HasDatabaseName("IX_IsGrubu_Proje_Kod");

            builder.HasIndex(i => new { i.ProjeId, i.ParentId })
                .HasDatabaseName("IX_IsGrubu_Proje_Parent");

            builder.HasIndex(i => i.FullPath)
                .HasDatabaseName("IX_IsGrubu_FullPath");
        }
    }
}