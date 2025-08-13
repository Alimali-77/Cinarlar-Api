using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services.Authentication;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.AltYukleniciPozAtamas;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.AltYukleniciSozlesmes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Claims;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Depos;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.DepoSirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.DigerGiders;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Idares;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.IhaleDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Ihales;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Malzemes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.MusteriYetkiliKisis;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Musteris;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozKitabis;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Pozs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeOnays;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Projes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeYetkiliKisis;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SantiyeIdares;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SantiyeSirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SiparisTalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SirketTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SozlesmeDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Stoks;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepDetays;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepGiders;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemeDetayKontrols;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemeDetays;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemeDetayYorums;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciKategoris;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciKisis;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciSubes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.UserNots;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.YaklasikMaliyets;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.AltYukleniciPozAtamas;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.AltYukleniciSozlesmes;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Claims;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Depos;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.DepoSirkets;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.DigerGiders;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Idares;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.IhaleDokumans;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Ihales;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Malzemes;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.MusteriYetkiliKisis;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Musteris;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.PozKitabis;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Pozs;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.ProjeDokumans;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.ProjeOnays;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Projes;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.ProjeYetkiliKisis;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.SantiyeIdares;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.SantiyeSirkets;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.SiparisTalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.SozlesmeDokumans;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Stoks;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepDetays;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepDokumans;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepGiders;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepMalzemeDetayKontrols;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepMalzemeDetays;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepMalzemeDetayYorums;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Taleps;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TedarikciDokumans;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TedarikciKategoris;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TedarikciKisis;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TedarikciSubes;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.UserNots;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.YaklasikMaliyets;
using Bilicisoft.Ozerka.OfferApp.Persistance.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Dokumans;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Dokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.IsGrubus;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.IsGrubus;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;
using FluentValidation;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Ilces;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Ils;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Ilces;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Ils;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajHesaplamas;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.PozMetrajHesaplamas;

namespace Bilicisoft.Ozerka.OfferApp.Persistance
{
    public static class ServiceRegistration
    {
        public static void AddPersistanceServices(this IServiceCollection services)
        {
            services.AddDbContextPool<BilicisoftSPKDbContext>
                (
                    options =>
                    options.UseSqlServer(Configuration.ConnectionString)
                 );

            #region IDENTITY
            services.AddIdentity<User, Role>(options =>
            {
                options.Password.RequiredLength = 3;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
            }).AddEntityFrameworkStores<BilicisoftSPKDbContext>().AddDefaultTokenProviders();
            #endregion

            #region UNIT OF WORK
            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
            #endregion

            #region REPOSITORY
            services.AddScoped<IClaimReadRepository, ClaimReadRepository>();
            services.AddScoped<IClaimWriteRepository, ClaimWriteRepository>();
            services.AddScoped<IKategoriReadRepository, KategoriReadRepository>();
            services.AddScoped<IKategoriWriteRepository, KategoriWriteRepository>();
            services.AddScoped<IMalzemeReadRepository, MalzemeReadRepository>();
            services.AddScoped<IMalzemeWriteRepository, MalzemeWriteRepository>();
            services.AddScoped<IDepoWriteRepository, DepoWriteRepository>();
            services.AddScoped<IDepoReadRepository, DepoReadRepository>();
            services.AddScoped<ISirketReadRepository, SirketReadRepository>();
            services.AddScoped<ISirketWriteRepository, SirketWriteRepository>();
            services.AddScoped<IStokReadRepository, StokReadRepository>();
            services.AddScoped<IStokWriteRepository, StokWriteRepository>();
            services.AddScoped<IIdareReadRepository, IdareReadRepository>();
            services.AddScoped<IIdareWriteRepository, IdareWriteRepository>();
            services.AddScoped<ISantiyeReadRepository, SantiyeReadRepository>();
            services.AddScoped<ISantiyeWriteRepository, SantiyeWriteRepository>();
            services.AddScoped<ISantiyeSirketWriteRepository, SantiyeSirketWriteRepository>();
            services.AddScoped<ISantiyeIdareWriteRepository, SantiyeIdareWriteRepository>();
            services.AddScoped<IDepoSirketWriteRepository, DepoSirketWriteRepository>();
            services.AddScoped<ITedarikciReadRepository, TedarikciReadRepository>();
            services.AddScoped<ITedarikciWriteRepository, TedarikciWriteRepository>();
            services.AddScoped<ITedarikciSubeWriteRepository, TedarikciSubeWriteRepository>();
            services.AddScoped<ITedarikciSubeReadRepository, TedarikciSubeReadRepository>();
            services.AddScoped<ITedarikciKisiReadRepository, TedarikciKisiReadRepository>();
            services.AddScoped<ITedarikciKisiWriteRepository, TedarikciKisiWriteRepository>();
            services.AddScoped<ITedarikciKategoriReadRepository, TedarikciKategoriReadRepository>();
            services.AddScoped<ITedarikciKategoriWriteRepository, TedarikciKategoriWriteRepository>();
            services.AddScoped<ITalepReadRepository, TalepReadRepository>();
            services.AddScoped<ITalepWriteRepository, TalepWriteRepository>();
            services.AddScoped<ITalepDokumanReadRepository, TalepDokumanReadRepository>();
            services.AddScoped<ITalepDokumanWriteRepository, TalepDokumanWriteRepository>();
            services.AddScoped<ITalepMalzemeReadRepository, TalepMalzemeReadRepository>();
            services.AddScoped<ITalepMalzemeWriteRepository, TalepMalzemeWriteRepository>();
            services.AddScoped<ITalepTeklifReadRepository, TalepTeklifReadRepository>();
            services.AddScoped<ITalepTeklifWriteRepository, TalepTeklifWriteRepository>();
            services.AddScoped<ITalepMalzemeDetayYorumReadRepository, TalepMalzemeDetayYorumReadRepository>();
            services.AddScoped<ITalepMalzemeDetayYorumWriteRepository, TalepMalzemeDetayYorumWriteRepository>();
            services.AddScoped<ITalepMalzemeDetayReadRepository, TalepMalzemeDetayReadRepository>();
            services.AddScoped<ITalepMalzemeDetayWriteRepository, TalepMalzemeDetayWriteRepository>();
            services.AddScoped<ITalepGiderReadRepository, TalepGiderReadRepository>();
            services.AddScoped<ITalepGiderWriteRepository, TalepGiderWriteRepository>();
            services.AddScoped<ITalepDetayReadRepository, TalepDetayReadRepository>();
            services.AddScoped<ISiparisTalepTeklifReadRepository, SiparisTalepTeklifReadRepository>();
            services.AddScoped<ISiparisTalepTeklifWriteRepository, SiparisTalepTeklifWriteRepository>();
            services.AddScoped<ITalepMalzemeDetayKontrolReadRepository, TalepMalzemeDetayKontrolReadRepository>();
            services.AddScoped<IUserNotReadRepository, UserNotReadRepository>();
            services.AddScoped<IUserNotWriteRepository, UserNotWriteRepository>();
            services.AddScoped<ITedarikciDokumanReadRepository, TedarikciDokumanReadRepository>();
            services.AddScoped<ITedarikciDokumanWriteRepository, TedarikciDokumanWriteRepository>();
            services.AddScoped<ISirketTedarikciReadRepository, SirketTedarikciReadRepository>();
            services.AddScoped<ISirketTedarikciWriteRepository, SirketTedarikciWriteRepository>();
            services.AddScoped<IIsGrubuReadRepository, IsGrubuReadRepository>();
            services.AddScoped<IIsGrubuWriteRepository, IsGrubuWriteRepository>();
            services.AddScoped<IDokumanReadRepository, DokumanReadRepository>();
            services.AddScoped<IDokumanWriteRepository, DokumanWriteRepository>();
            services.AddScoped<IProjeReadRepository, ProjeReadRepository>();
            services.AddScoped<IProjeWriteRepository, ProjeWriteRepository>();
            services.AddScoped<IMusteriReadRepository, MusteriReadRepository>();
            services.AddScoped<IMusteriWriteRepository, MusteriWriteRepository>();
            services.AddScoped<IMusteriYetkiliKisiReadRepository, MusteriYetkiliKisiReadRepository>();
            services.AddScoped<IMusteriYetkiliKisiWriteRepository, MusteriYetkiliKisiWriteRepository>();
            services.AddScoped<IIhaleReadRepository, IhaleReadRepository>();
            services.AddScoped<IIhaleWriteRepository, IhaleWriteRepository>();
            services.AddScoped<IYaklasikMaliyetReadRepository, YaklasikMaliyetReadRepository>();
            services.AddScoped<IYaklasikMaliyetWriteRepository, YaklasikMaliyetWriteRepository>();
            services.AddScoped<IPozMetrajReadRepository, PozMetrajReadRepository>();
            services.AddScoped<IPozMetrajWriteRepository, PozMetrajWriteRepository>();
            services.AddScoped<IPozReadRepository, PozReadRepository>();
            services.AddScoped<IPozWriteRepository, PozWriteRepository>();
            services.AddScoped<IPozKitabiReadRepository, PozKitabiReadRepository>();
            services.AddScoped<IPozKitabiWriteRepository, PozKitabiWriteRepository>();
            services.AddScoped<IDigerGiderReadRepository, DigerGiderReadRepository>();
            services.AddScoped<IDigerGiderWriteRepository, DigerGiderWriteRepository>();
            services.AddScoped<ISozlesmeReadRepository, SozlesmeReadRepository>();
            services.AddScoped<ISozlesmeWriteRepository, SozlesmeWriteRepository>();
            services.AddScoped<IAltYukleniciSozlesmeReadRepository, AltYukleniciSozlesmeReadRepository>();
            services.AddScoped<IAltYukleniciSozlesmeWriteRepository, AltYukleniciSozlesmeWriteRepository>();
            services.AddScoped<IAltYukleniciPozAtamaReadRepository, AltYukleniciPozAtamaReadRepository>();
            services.AddScoped<IAltYukleniciPozAtamaWriteRepository, AltYukleniciPozAtamaWriteRepository>();
            services.AddScoped<IProjeYetkiliKisiReadRepository, ProjeYetkiliKisiReadRepository>();
            services.AddScoped<IProjeYetkiliKisiWriteRepository, ProjeYetkiliKisiWriteRepository>();
            services.AddScoped<IProjeOnayReadRepository, ProjeOnayReadRepository>();
            services.AddScoped<IProjeOnayWriteRepository, ProjeOnayWriteRepository>();
            services.AddScoped<IProjeDokumanReadRepository, ProjeDokumanReadRepository>();
            services.AddScoped<IProjeDokumanWriteRepository, ProjeDokumanWriteRepository>();
            services.AddScoped<IIhaleDokumanReadRepository, IhaleDokumanReadRepository>();
            services.AddScoped<IIhaleDokumanWriteRepository, IhaleDokumanWriteRepository>();
            services.AddScoped<ISozlesmeDokumanReadRepository, SozlesmeDokumanReadRepository>();
            services.AddScoped<ISozlesmeDokumanWriteRepository, SozlesmeDokumanWriteRepository>();

            services.AddScoped<IIlReadRepository, IlReadRepository>();
            services.AddScoped<IIlWriteRepository, IlWriteRepository>();
            services.AddScoped<IIlceReadRepository, IlceReadRepository>();
            services.AddScoped<IIlceWriteRepository, IlceWriteRepository>();

            services.AddScoped<IPozMetrajHesaplamaReadRepository, PozMetrajHesaplamaReadRepository>();
            services.AddScoped<IPozMetrajHesaplamaWriteRepository, PozMetrajHesaplamaWriteRepository>();

            #endregion

            #region SERVICE
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IClaimService, ClaimService>();
            services.AddScoped<IKategoriService, KategoriService>();
            services.AddScoped<IMalzemeService, MalzemeService>();
            services.AddScoped<IDepoService, DepoService>();
            services.AddScoped<ISirketService, SirketService>();
            services.AddScoped<IStokService, StokService>();
            services.AddScoped<IIdareService, IdareService>();
            services.AddScoped<ISantiyeService, SantiyeService>();
            services.AddScoped<ITedarikciService, TedarikciService>();
            services.AddScoped<ITedarikciSubeService, TedarikciSubeService>();
            services.AddScoped<ITedarikciKisiService, TedarikciKisiService>();
            services.AddScoped<ITedarikciKategoriService, TedarikciKategoriService>();
            services.AddScoped<ITalepService, TalepService>();
            services.AddScoped<ITalepMalzemeService, TalepMalzemeService>();
            services.AddScoped<ITalepDokumanService, TalepDokumanService>();
            services.AddScoped<ITalepTeklifService, TalepTeklifService>();
            services.AddScoped<ITalepMalzemeDetayYorumService, TalepMalzemeDetayYorumService>();
            services.AddScoped<ITalepMalzemeDetayService, TalepMalzemeDetayService>();
            services.AddScoped<ITalepGiderService, TalepGiderService>();
            services.AddScoped<ITalepDetayService, TalepDetayService>();
            services.AddScoped<ISiparisTalepTeklifService, SiparisTalepTeklifService>();
            services.AddScoped<ITalepMalzemeDetayKontrolService, TalepMalzemeDetayKontrolService>();
            services.AddScoped<IUserNotService, UserNotService>();
            services.AddScoped<ITedarikciDokumanService, TedarikciDokumanService>();
            services.AddScoped<ISirketTedarikciService, SirketTedarikciService>();
            services.AddScoped<IIsGrubuService, IsGrubuService>();
            services.AddScoped<IMusteriService, MusteriService>();
            services.AddScoped<IProjeService, ProjeService>();
            services.AddScoped<IIhaleService, IhaleService>();
            services.AddScoped<IYaklasikMaliyetService, YaklasikMaliyetService>();
            services.AddScoped<IPozService, PozService>();
            services.AddScoped<ISozlesmeService, SozlesmeService>();
            services.AddScoped<IAltYukleniciSozlesmeService, AltYukleniciSozlesmeService>();
            services.AddScoped<IProjeDokumanService, ProjeDokumanService>();
            services.AddScoped<ITeknikOfisSatinalmaService, TeknikOfisSatinalmaService>();
            services.AddScoped<IPozMetrajService, PozMetrajService>();

            services.AddScoped<IIlService, IlService>();
            services.AddScoped<IIlceService, IlceService>();
            services.AddScoped<IPozMetrajHesaplamaService, PozMetrajHesaplamaService>();
            services.AddScoped<IExcelImportService, ExcelImportService>();

            #endregion

            /* AUTH SERVICE - CORRECT REGISTRATION */
            services.AddScoped<AuthService>();
            services.AddScoped<IAuthService>(provider => provider.GetRequiredService<AuthService>());
            services.AddScoped<IInternalAuthentication>(provider => provider.GetRequiredService<AuthService>());
            services.AddScoped<IExternalAuthentication>(provider => provider.GetRequiredService<AuthService>());
        }
    }
}