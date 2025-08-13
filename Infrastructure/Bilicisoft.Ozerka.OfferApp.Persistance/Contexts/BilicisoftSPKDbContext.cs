using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Contexts
{
    public class BilicisoftSPKDbContext : IdentityDbContext<User, Role, long>
    {
        public BilicisoftSPKDbContext(DbContextOptions options) : base(options)
        {
        }

        // Existing DbSet properties
        public DbSet<Claim> Claims { get; set; }
        public DbSet<Sirket> Sirkets { get; set; }
        public DbSet<Kategori> Kategoris { get; set; }
        public DbSet<Malzeme> Malzemes { get; set; }
        public DbSet<Depo> Depos { get; set; }
        public DbSet<DepoSirket> DepoSirkets { get; set; }
        public DbSet<DepoMalzemeStok> DepoMalzemeStoks { get; set; }
        public DbSet<DepoMalzemeStokDetay> DepoMalzemeStokDetays { get; set; }
        public DbSet<Santiye> Santiyes { get; set; }
        public DbSet<Idare> Idares { get; set; }
        public DbSet<SantiyeSirket> SantiyeSirket { get; set; }
        public DbSet<SantiyeIdare> SantiyeIdares { get; set; }
        public DbSet<Tedarikci> Tedarikcis { get; set; }
        public DbSet<TedarikciSube> TedarikciSubes { get; set; }
        public DbSet<TedarikciKategori> TedarikciKategoris { get; set; }
        public DbSet<TedarikciKisi> TedarikciKisis { get; set; }
        public DbSet<SirketTedarikci> SirketTedarikcis { get; set; }
        public DbSet<Talep> Taleps { get; set; }
        public DbSet<TalepDokuman> TalepDokumans { get; set; }
        public DbSet<TalepTedarikci> TalepTedarikcis { get; set; }
        public DbSet<TalepMalzeme> TalepMalzemes { get; set; }
        public DbSet<TalepUser> TalepUsers { get; set; }
        public DbSet<Dokuman> Dokumans { get; set; }
        public DbSet<TalepTeklif> TalepTeklifs { get; set; }
        public DbSet<TalepMalzemeDetay> TalepMalzemeDetays { get; set; }
        public DbSet<TalepMalzemeDetayYorum> TalepMalzemeDetayYorums { get; set; }
        public DbSet<TalepGider> TalepGiders { get; set; }
        public DbSet<TalepDetay> TalepDetays { get; set; }
        public DbSet<TalepNot> TalepNots { get; set; }
        public DbSet<SiparisTalepTeklif> SiparisTalepTeklifs { get; set; }
        public DbSet<TalepMalzemeDetayKontrol> TalepMalzemeDetayKontrols { get; set; }
        public DbSet<UserSantiye> UserSantiyes { get; set; }
        public DbSet<UserNot> UserNots { get; set; }
        public DbSet<TedarikciDokuman> TedarikciDokumans { get; set; }

        // Technical Office module DbSet properties
        public DbSet<Proje> Projes { get; set; }
        public DbSet<Musteri> Musteris { get; set; }
        public DbSet<MusteriYetkiliKisi> MusteriYetkiliKisis { get; set; }
        public DbSet<Ihale> Ihales { get; set; }
        public DbSet<YaklasikMaliyet> YaklasikMaliyets { get; set; }
        public DbSet<PozMetraj> PozMetrajs { get; set; }
        public DbSet<DigerGider> DigerGiders { get; set; }
        public DbSet<Poz> Pozs { get; set; }
        public DbSet<PozKitabi> PozKitabis { get; set; }
        public DbSet<Sozlesme> Sozlesmes { get; set; }
        public DbSet<AltYukleniciSozlesme> AltYukleniciSozlesmes { get; set; }
        public DbSet<AltYukleniciPozAtama> AltYukleniciPozAtamas { get; set; }
        public DbSet<ProjeYetkiliKisi> ProjeYetkiliKisis { get; set; }
        public DbSet<ProjeOnay> ProjeOnays { get; set; }
        public DbSet<ProjeDokuman> ProjeDokumans { get; set; }
        public DbSet<IhaleDokuman> IhaleDokumans { get; set; }
        public DbSet<SozlesmeDokuman> SozlesmeDokumans { get; set; }

        // IsGrubu module
        public DbSet<IsGrubu> IsGrublari { get; set; }

        // Il and Ilce DbSets
        public DbSet<Il> Ils { get; set; }
        public DbSet<Ilce> Ilces { get; set; }

        // NEW: PozMetrajHesaplama DbSet
        public DbSet<PozMetrajHesaplama> PozMetrajHesaplamalari { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Identity table configurations
            builder.Entity<User>(entity => { entity.ToTable(name: "Users"); });
            builder.Entity<Role>(entity => { entity.ToTable(name: "Roles"); });
            builder.Entity<IdentityUserRole<long>>(entity => { entity.ToTable("UserRoles"); });
            builder.Entity<IdentityUserClaim<long>>(entity => { entity.ToTable("UserClaims"); });
            builder.Entity<IdentityUserLogin<long>>(entity => { entity.ToTable("UserLogins"); });
            builder.Entity<IdentityUserToken<long>>(entity => { entity.ToTable("UserTokens"); });
            builder.Entity<IdentityRoleClaim<long>>(entity => { entity.ToTable("RoleClaims"); });

            // Apply configurations from assembly
            builder.ApplyConfigurationsFromAssembly(GetType().Assembly);

            // Configure decimal properties to avoid truncation warnings
            ConfigureDecimalPrecisions(builder);
        }

        private void ConfigureDecimalPrecisions(ModelBuilder builder)
        {
            // AltYukleniciSozlesme decimal properties
            builder.Entity<AltYukleniciSozlesme>()
                .Property(e => e.SozlesmeBedeli)
                .HasPrecision(18, 4);

            // AltYukleniciPozAtama decimal properties
            builder.Entity<AltYukleniciPozAtama>(entity =>
            {
                entity.Property(e => e.BirimFiyat).HasPrecision(18, 4);
                entity.Property(e => e.Miktar).HasPrecision(18, 4);
                entity.Property(e => e.ToplamTutar).HasPrecision(18, 4);
            });

            // DigerGider decimal properties
            builder.Entity<DigerGider>(entity =>
            {
                entity.Property(e => e.Adet).HasPrecision(18, 4);
                entity.Property(e => e.BirimFiyat).HasPrecision(18, 4);
                entity.Property(e => e.Tutar).HasPrecision(18, 4);
            });

            // Ihale decimal properties - UPDATED WITH NEW PROPERTIES
            builder.Entity<Ihale>(entity =>
            {
                entity.Property(e => e.AvanYuzdesi).HasPrecision(5, 2);
                entity.Property(e => e.ItirazSikayetBedeli).HasPrecision(18, 2);
                entity.Property(e => e.ToplamInsaatAlaniM2).HasPrecision(18, 2);
                entity.Property(e => e.Kur).HasPrecision(10, 4);
                entity.Property(e => e.IsDeneyimOrani).HasPrecision(5, 2);
            });

            // Poz decimal properties
            builder.Entity<Poz>()
                .Property(e => e.BirimFiyat)
                .HasPrecision(18, 4);

            // PozMetraj decimal properties (Updated with complete list)
            builder.Entity<PozMetraj>(entity =>
            {
                // Basic decimal properties
                entity.Property(e => e.BirimFiyat).HasPrecision(18, 4);
                entity.Property(e => e.Miktar).HasPrecision(18, 4);
                entity.Property(e => e.SecilenFiyat).HasPrecision(18, 4);

                // Satinalma properties
                entity.Property(e => e.SatinalmaIscilik).HasPrecision(18, 4);
                entity.Property(e => e.SatinalmaMontaj).HasPrecision(18, 4);
                entity.Property(e => e.SatinalmaNakliye).HasPrecision(18, 4);
                entity.Property(e => e.SatinalmaToplamFiyat).HasPrecision(18, 4);

                // Teknik Ofis properties
                entity.Property(e => e.IscilikNakliyeMontaj).HasPrecision(18, 4);
                entity.Property(e => e.Malzeme).HasPrecision(18, 4);

                // Cost calculation properties - UPDATED!
                entity.Property(e => e.ToplamYaklasikMaliyet).HasPrecision(18, 4);
                entity.Property(e => e.ToplamHamMaliyet).HasPrecision(18, 4);
                entity.Property(e => e.MuteahhitKari).HasPrecision(18, 4);
                entity.Property(e => e.ToplamHamMaliyetWithKar).HasPrecision(18, 4);
            });

            // NEW: PozMetrajHesaplama decimal properties
            builder.Entity<PozMetrajHesaplama>(entity =>
            {
                entity.Property(e => e.Adet).HasPrecision(18, 4);
                entity.Property(e => e.Boy).HasPrecision(18, 4);
                entity.Property(e => e.En).HasPrecision(18, 4);
                entity.Property(e => e.Yukseklik).HasPrecision(18, 4);
                entity.Property(e => e.Azi).HasPrecision(18, 8); // Higher precision for calculated values
            });

            // Sozlesme decimal properties
            // Sozlesme decimal properties - FIXED: Updated property names
            builder.Entity<Sozlesme>(entity =>
            {
                // ACTUAL DATABASE FIELDS - Percentage values stored in DB
                entity.Property(e => e.DamgaVergisiYuzde).HasPrecision(5, 2);
                entity.Property(e => e.KDVTevkifatiYuzde).HasPrecision(5, 2);
                entity.Property(e => e.StopajYuzde).HasPrecision(5, 2);
                entity.Property(e => e.AvansTutariYuzde).HasPrecision(5, 2);
                entity.Property(e => e.AvansKesintisiYuzde).HasPrecision(5, 2);
                entity.Property(e => e.IhzaratMiktariYuzde).HasPrecision(5, 2);
                entity.Property(e => e.NakitTeminatYuzde).HasPrecision(5, 2);

                // ACTUAL DATABASE FIELDS - Currency amounts stored in DB
                entity.Property(e => e.KesinTeminatTutari).HasPrecision(18, 4);
                entity.Property(e => e.SozlesmeBedeli).HasPrecision(18, 4);
                entity.Property(e => e.ZeyilnameDahilToplamSozlesmeBedeli).HasPrecision(18, 4);
                entity.Property(e => e.HakedisOdemeDovizKuru).HasPrecision(10, 4);
                entity.Property(e => e.AvansTeminatMektubuMiktari).HasPrecision(18, 4);
                entity.Property(e => e.KesinTeminatMektubuMiktari).HasPrecision(18, 4);

                // IGNORE CALCULATED PROPERTIES - These should not be mapped to database columns
                entity.Ignore(e => e.AvansTutari);
                entity.Ignore(e => e.AvansKesintisi);
                entity.Ignore(e => e.IhzaratMiktari);
                entity.Ignore(e => e.NakitTeminatMiktari);
                entity.Ignore(e => e.DamgaVergisiTutari);
                entity.Ignore(e => e.KDVTevkifatiTutari);
                entity.Ignore(e => e.StopajTutari);
                entity.Ignore(e => e.ToplamKesintiler);
                entity.Ignore(e => e.NetOdenecekTutar);
                entity.Ignore(e => e.YukleniciUnvan);
                entity.Ignore(e => e.YukleniciAdres);
                entity.Ignore(e => e.YukleniciTelefon);
                entity.Ignore(e => e.YukleniciEmail);
                entity.Ignore(e => e.YukleniciVergiNo);
                entity.Ignore(e => e.YukleniciVergiDaire);
                entity.Ignore(e => e.YukleniciMersisNo);
                entity.Ignore(e => e.IsActive);
                entity.Ignore(e => e.SuresiYakinlasiyorMu);
            });

            // YaklasikMaliyet decimal properties
            builder.Entity<YaklasikMaliyet>(entity =>
            {
                entity.Property(e => e.GenelToplam).HasPrecision(18, 4);
                entity.Property(e => e.MuteahhitKarOrani).HasPrecision(18, 4);
                entity.Property(e => e.MuteahhitKarTutari).HasPrecision(18, 4);
                entity.Property(e => e.ToplamMaliyet).HasPrecision(18, 4);
            });

            // Configure any other decimal properties in other entities
            ConfigureOtherDecimalProperties(builder);
        }

        private void ConfigureOtherDecimalProperties(ModelBuilder builder)
        {
            // Configure decimal properties in any existing entities if they have decimal fields
            if (typeof(TalepMalzeme).GetProperties().Any(p => p.PropertyType == typeof(decimal) || p.PropertyType == typeof(decimal?)))
            {
                // Configure TalepMalzeme decimal properties if any exist
                // Example: builder.Entity<TalepMalzeme>().Property(e => e.SomeDecimalProperty).HasPrecision(18, 4);
            }

            // Configure any other entities with decimal properties as needed
            // This method can be expanded as new entities with decimal properties are added
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            // Optional: Add additional configuration here if needed
            // Example: Logging, connection string modifications, etc.
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var datas = ChangeTracker.Entries<BaseEntity>();
            foreach (var data in datas)
            {
                _ = data.State switch
                {
                    EntityState.Added => data.Entity.EklemeTarih = DateTime.UtcNow,
                    EntityState.Modified => data.Entity.GuncellemeTarih = DateTime.UtcNow,
                    _ => DateTime.UtcNow
                };
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        // Optional: Add custom methods for bulk operations if needed
        public async Task<int> BulkDeletePozMetrajHesaplamaAsync(long pozMetrajId, CancellationToken cancellationToken = default)
        {
            return await PozMetrajHesaplamalari
                .Where(h => h.PozMetrajId == pozMetrajId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(h => h.Durum, Domain.Enums.CommonStatus.Deactive)
                    .SetProperty(h => h.GuncellemeTarih, DateTime.UtcNow), cancellationToken);
        }

        public async Task<decimal> CalculateTotalAziAsync(long pozMetrajId, CancellationToken cancellationToken = default)
        {
            return await PozMetrajHesaplamalari
                .Where(h => h.PozMetrajId == pozMetrajId && h.Durum == Domain.Enums.CommonStatus.Active)
                .SumAsync(h => h.IsMinha ? -h.Azi : h.Azi, cancellationToken);
        }
    }
}