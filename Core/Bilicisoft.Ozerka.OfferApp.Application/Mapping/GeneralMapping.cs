using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Dashboards;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Depos;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Idares;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ihales;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ilces;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ils;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Musteris;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajHesaplamas;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Pozs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Roles;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.SiparisTalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.SirketTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Stoks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepDetays;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemeDetayKontrols;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemeDetayYorums;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciSubes;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Commands.CreateAltYukleniciSozlesme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Commands.UpdateAltYukleniciSozlesme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Auth.Commands;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Auth.Commands.LoginRefreshTokenUser;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Claims.Queries.GetClaims;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Dashboards.Queries.GetDashboardByTalep;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Commands.CreateDepo;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Commands.UpdateDepo;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoBySantiye;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Commands.CreateDigerGider;
using Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Commands.UpdateDigerGider;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Commands.CreateIdare;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Commands.UpdateIdare;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdareById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdareFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdaresDropdown;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Commands.CreateIhale;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Commands.UpdateIhale;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.CreateIlce;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.UpdateIlce;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Queries.GetIlcesBySehirId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.CreateIl;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.UpdateIl;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Queries.GetIlsDropdown;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.BulkCreateTree;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.CloneTree;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.CreateIsGrubu;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.UpdateIsGrubu;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.CreateKategori;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.UpdateKategori;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategoriById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategoris;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategorisDropdown;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategorisFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Commands.CreateMalzeme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Commands.UpdateMalzeme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilterByKategori;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilterBySirket;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Commands.CreateMusteri;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Commands.UpdateMusteri;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusteriById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusterisDropdown;
using Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.CreateMusteriYetkiliKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.UpdateMusteriYetkiliKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Queries.GetMusteriYetkiliKisisByMusteriId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Commands.CreatePozKitabi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Commands.UpdatePozKitabi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Queries.GetPozKitabis;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.BulkSavePozMetrajHesaplama;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.CreatePozMetrajHesaplama;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.UpdatePozMetrajHesaplama;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.CreatePozMetraj;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.UpdatePozMetraj;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.CreatePoz;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.UpdatePoz;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozByKod;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.CreateProje;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.UpdateProje;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.CreateProjeYetkiliKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.UpdateProjeYetkiliKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Commands.CreateRole;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Commands.UpdateRole;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Queries.GetRoleById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Queries.GetRoles;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Commands.CreateSantiye;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Commands.UpdateSantiye;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeBySef;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyesBySirketId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Commands.CreateOrUpdateSTT;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTByIrsaliyeNo;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTListFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetAllSirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetAssociatedTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetSirketById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetSirketDropdown;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.CreateSirketTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikciById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikciFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikcisBySirket;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikcisByTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Commands.CreateSozlesme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Commands.UpdateSozlesme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Commands.CreateStok;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetDepoByStoks;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetDepoMalzemeById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetStokByMalzemeAndDepo;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDetays.Queries.GetTalepDetayByTalepId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDokumans.Queries.GetTalepDokumanByTalepId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Commands.CreateOrUpdateTalepGider;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Queries.GetTalepGiderFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayKontrols.Queries.GetTMDKFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Commands.CreateTalepMalzemeDetayYorum;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Queries.GetTalepMalzemeDetayYorumsById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Queries.GetTMDYorumsByTalepMalzemeId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.CreateTalepMalzeme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.UpdateTalepMalzeme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Queries.GetTalepMalzemeByTalepId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.CreateTalep;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.UpdateTalep;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.UpdateTalepBySatis;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepDetailById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepKontrolList;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepsByTalepId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifDokumans.Queries.GetTalepTeklifDokumansByTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifByTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifDetay;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifDokumansByTalepTeklifId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Commands.CreateTedarikciDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Queries.GetTedarikciDokumanByYetkili;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Queries.GetTedarikciDokumanFilters;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKategoris.Queries.GetTedarikciKategoriByTedarikciId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Commands.CreateTedarikciKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Queries.GetTedarikciKisiFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.CreateTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.UpdateTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetAllTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetAssociatedSirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciByKategori;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciDetailById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Commands.CreateTedarikciSube;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Queries.GetTedarikciSubeFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Commands.CreateTalepTeklif;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetSelectTalepTeklif;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepByTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifCompare;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifMalzemeDetay;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifResume;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTekliTalepFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.UserNots.Commands.CreateUserNot;
using Bilicisoft.Ozerka.OfferApp.Application.Features.UserNots.Queries.GetUserNots;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Commands.CreateUser;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Commands.UpdateUser;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetTeknikOfisUsers;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUserById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUserFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUsers;
using Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Commands.CreateYaklasikMaliyet;
using Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Commands.UpdateYaklasikMaliyet;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Mapping;

public class GeneralMapping : Profile
{
    public GeneralMapping()
    {
        #region Role
        CreateMap<CreateRoleCommandRequest, RoleCreateModel>()
            .ReverseMap();
        CreateMap<UpdateRoleCommandRequest, RoleUpdateModel>()
            .ReverseMap();
        CreateMap<GetRolesQueryResponse, Role>()
            .ReverseMap();
        CreateMap<GetRoleByIdQueryResponse, RoleSingleVM>()
            .ReverseMap();
        #endregion

        #region User
        CreateMap<CreateUserCommandRequest, UserCreateModel>()
            .ReverseMap();
        CreateMap<UpdateUserCommandRequest, UserUpdateModel>()
            .ReverseMap();
        CreateMap<GetUsersQueryResponse, UserListVM>()
            .ReverseMap();
        CreateMap<GetUserFilterQueryResponse, UserTalepListVM>()
            .ReverseMap();
        CreateMap<GetUserByIdQueryResponse, UserTalepSingleVM>()
            .ReverseMap();
        CreateMap<User, GetTeknikOfisUsersQueryResponse>()
            .ForMember(f => f.Role, opt => opt.Ignore());
        #endregion

        #region Auth
        CreateMap<LoginUserCommandResponse, Token>()
            .ReverseMap();
        CreateMap<LoginRefreshTokenUserCommandResponse, Token>()
            .ReverseMap();
        #endregion

        #region Claim
        CreateMap<GetClaimsQueryResponse, Claim>()
            .ReverseMap();
        #endregion

        #region Kategori
        CreateMap<Kategori, GetKategorisQueryResponse>()
            .ReverseMap();
        CreateMap<CreateKategoriCommandRequest, Kategori>()
            .ReverseMap();
        CreateMap<UpdateKategoriCommandRequest, Kategori>()
            .ReverseMap();
        CreateMap<GetKategorisDropdownQueryResponse, KategoriDropdownModel>()
            .ReverseMap();
        CreateMap<Kategori, GetKategorisFilterQueryResponse>()
            .ForMember(f => f.KategoriAd, opt => opt.MapFrom(m => m.Kategori1 != null ? m.Kategori1.Ad : "-"))
            .ReverseMap();
        CreateMap<Kategori, GetKategoriByIdQueryResponse>()
            .ForMember(f => f.UstKategoriAd, opt => opt.MapFrom(m => m.Kategori1 != null ? m.Kategori1.Ad : ""))
            .ReverseMap();
        #endregion

        #region Malzeme
        CreateMap<CreateMalzemeCommandRequest, Malzeme>()
            .ReverseMap();
        CreateMap<UpdateMalzemeCommandRequest, Malzeme>()
            .ReverseMap();

        // Updated mappings with company information
        CreateMap<Malzeme, GetMalzemeFilterQueryResponse>()
            .ForMember(f => f.KategoriAd, opt => opt.MapFrom(m => m.Kategori != null ? m.Kategori.Ad : "-"))
            .ForMember(f => f.SirketAd, opt => opt.MapFrom(m => m.Sirket != null ? m.Sirket.Ad : null))
            .ReverseMap();

        CreateMap<Malzeme, GetMalzemeFilterByKategoriQueryResponse>()
            .ForMember(f => f.KategoriAd, opt => opt.MapFrom(m => m.Kategori != null ? m.Kategori.Ad : "-"))
            .ForMember(f => f.SirketAd, opt => opt.MapFrom(m => m.Sirket != null ? m.Sirket.Ad : null))
            .ReverseMap();

        CreateMap<Malzeme, GetMalzemeFilterBySirketQueryResponse>()
            .ForMember(f => f.KategoriAd, opt => opt.MapFrom(m => m.Kategori != null ? m.Kategori.Ad : "-"))
            .ForMember(f => f.SirketAd, opt => opt.MapFrom(m => m.Sirket != null ? m.Sirket.Ad : "-"))
            .ForMember(f => f.KategoriId, opt => opt.MapFrom(m => m.KategoriId))
            .ReverseMap();

        CreateMap<GetMalzemeByIdQueryResponse, Malzeme>()
            .ReverseMap();
        #endregion

        #region Depo
        CreateMap<CreateDepoCommandRequest, Depo>()
            .ReverseMap();
        CreateMap<Depo, GetDepoFilterQueryResponse>()
            .ForMember(f => f.DepoSorumlusu, opt => opt.MapFrom(m => m.User.AdSoyad))
            .ReverseMap();
        CreateMap<GetDepoByIdQueryResponse, Depo>()
            .ReverseMap();
        CreateMap<UpdateDepoCommandRequest, Depo>()
            .ReverseMap();
        CreateMap<GetDepoBySantiyeQueryResponse, DepoDropdownVM>()
            .ReverseMap();
        #endregion

        #region Stok
        CreateMap<CreateStokCommandRequest, DepoMalzemeStok>()
            .ReverseMap();
        CreateMap<GetDepoByStoksQueryResponse, StokDepoListVM>()
            .ReverseMap();
        CreateMap<GetDepoMalzemeByIdResponse, DepoMalzemeStokDetay>()
            .ReverseMap();
        CreateMap<GetStokByMalzemeAndDepoQueryResponse, TalepMalzemeDepoStokVM>()
            .ReverseMap();
        #endregion

        #region Analiz
        CreateMap<GetIdaresDropdownQueryResponse, IdareListVM>()
            .ReverseMap();
        #endregion

        #region Santiye
        CreateMap<CreateSantiyeCommandRequest, Santiye>()
            .ReverseMap();
        CreateMap<UpdateSantiyeCommandRequest, Santiye>()
            .ReverseMap();
        CreateMap<GetSantiyeByIdQueryResponse, SantiyeSingleVM>()
            .ReverseMap();
        CreateMap<Santiye, GetSantiyeFilterQueryResponse>()
            .ForMember(f => f.UserAdSoyad, opt => opt.MapFrom(m => m.User.AdSoyad))
            .ReverseMap();
        CreateMap<GetSantiyeBySefQueryResponse, SantiyeListDropdownVM>()
            .ReverseMap();
        CreateMap<SantiyeListDropdownVM, GetSantiyesBySirketIdQueryResponse>();

        #endregion

        #region Tedarikci
        CreateMap<GetTedarikciByIdQueryResponse, TedarikciSingleVM>()
            .ReverseMap();
        CreateMap<GetTedarikciFilterQueryResponse, TedarikciListVM>()
            .ReverseMap();
        CreateMap<CreateTedarikciCommandRequest, Tedarikci>()
            .ReverseMap();
        CreateMap<UpdateTedarikciCommandRequest, Tedarikci>()
            .ReverseMap();
        CreateMap<GetTedarikciSubeFilterQueryResponse, TedarikciSube>()
            .ReverseMap(); // Tedarikci Sube
        CreateMap<CreateTedarikciSubeCommandRequest, TedarikciSube>()
           .ReverseMap(); // Tedarikci Sube
        CreateMap<CreateTedarikciKisiCommandRequest, TedarikciKisi>()
            .ReverseMap(); // Tedarikçi Kişi
        CreateMap<TedarikciKisi, GetTedarikciKisiFilterQueryResponse>()
            .ForMember(f => f.TedarikciSubeAd, opt => opt.MapFrom(m => m.TedarikciSube.Ad))
            .ReverseMap(); // Tedarikçi Kişi
        CreateMap<GetTedarikciDetailByIdQueryResponse, TedarikciDetailVM>()
            .ReverseMap(); // Tedarikçi Detay
        CreateMap<KategoriDropdownVM, GetTedarikciKategoriByTedarikciIdQueryResponse>()
            .ReverseMap(); // Tedarikçi Kategori
        CreateMap<GetTedarikciByKategoriQueryResponse, TedarikciTalepListVM>()
            .ReverseMap();

        CreateMap<Tedarikci, GetAllTedarikcisQueryResponse>()
          .ForMember(dest => dest.Kategoris, opt => opt.MapFrom(src => src.TedarikciKategoris))
          .ForMember(dest => dest.SirketCount, opt => opt.MapFrom(src => src.SirketTedarikcis.Count))
          .ReverseMap();

        CreateMap<TedarikciKategori, KategoriByTedarikciListVM>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Kategori.Id))
            .ForMember(dest => dest.Ad, opt => opt.MapFrom(src => src.Kategori.Ad))
            .ReverseMap();

        // SirketBriefVM for GetAssociatedSirketsQueryResponse
        CreateMap<SirketBriefVM, GetAssociatedSirketsQueryResponse>().ReverseMap();
        #endregion

        #region Sirket
        // For the dropdown
        CreateMap<SirketListDropdownVM, GetSirketDropdownQueryResponse>().ReverseMap();
        // For listing
        CreateMap<Sirket, SirketListVM>()
            .ForMember(dest => dest.TedarikciCount, opt => opt.MapFrom(src => src.SirketTedarikcis.Count))
            .ReverseMap();
        // For detail
        CreateMap<Sirket, SirketDetailVM>().ReverseMap();
        // For create
        CreateMap<SirketCreateModel, Sirket>();
        // For update
        CreateMap<SirketUpdateModel, Sirket>();
        // For GetAllSirketsQueryResponse
        CreateMap<Sirket, GetAllSirketsQueryResponse>()
            .IncludeBase<Sirket, SirketListVM>()
            .ReverseMap();
        // For GetSirketByIdQueryResponse
        CreateMap<Sirket, GetSirketByIdQueryResponse>()
            .IncludeBase<Sirket, SirketDetailVM>()
            .ReverseMap();
        // TedarikciBriefVM for GetAssociatedTedarikcisQueryResponse
        CreateMap<TedarikciBriefVM, GetAssociatedTedarikcisQueryResponse>().ReverseMap();
        #endregion

        #region SirketTedarikci
        CreateMap<CreateSirketTedarikciCommandRequest, SirketTedarikci>()
            .ReverseMap();
        CreateMap<Features.SirketTedarikcis.Commands.UpdateSirketTedarikci.UpdateSirketTedarikciCommandRequest, SirketTedarikci>()
            .ReverseMap();
        CreateMap<SirketTedarikci, GetSirketTedarikciByIdQueryResponse>()
            .ForMember(dest => dest.SirketAd, opt => opt.MapFrom(src => src.Sirket.Ad))
            .ForMember(dest => dest.TedarikciAd, opt => opt.MapFrom(src => src.Tedarikci.Ad))
            .ReverseMap();
        CreateMap<SirketTedarikci, GetSirketTedarikciFilterQueryResponse>()
            .ForMember(dest => dest.SirketAd, opt => opt.MapFrom(src => src.Sirket.Ad))
            .ForMember(dest => dest.TedarikciAd, opt => opt.MapFrom(src => src.Tedarikci.Ad))
            .ReverseMap();
        CreateMap<SirketTedarikci, GetSirketTedarikcisBySirketQueryResponse>()
            .ForMember(dest => dest.SirketAd, opt => opt.MapFrom(src => src.Sirket.Ad))
            .ForMember(dest => dest.TedarikciAd, opt => opt.MapFrom(src => src.Tedarikci.Ad))
            .ReverseMap();
        CreateMap<SirketTedarikci, GetSirketTedarikcisByTedarikciQueryResponse>()
            .ForMember(dest => dest.SirketAd, opt => opt.MapFrom(src => src.Sirket.Ad))
            .ForMember(dest => dest.TedarikciAd, opt => opt.MapFrom(src => src.Tedarikci.Ad))
            .ReverseMap();
        CreateMap<SirketTedarikciListVM, SirketTedarikci>()
            .ReverseMap();
        CreateMap<SirketTedarikciListVM, GetSirketTedarikcisByTedarikciQueryResponse>().ReverseMap();

        #endregion

        #region Talep
        CreateMap<CreateTalepCommandRequest, Talep>()
            .ReverseMap();
        CreateMap<UpdateTalepCommandRequest, Talep>()
            .ReverseMap();
        CreateMap<GetTalepByIdQueryResponse, TalepSingleVM>()
            .ReverseMap();
        //CreateMap<Talep, GetTalepFilterQueryResponse>()
        //    .ForMember(f => f.DepoAd, opt => opt.MapFrom(m => m.Depo != null ? m.Depo.Ad : "-"))
        //    .ForMember(f => f.SantiyeAd, opt => opt.MapFrom(m => m.Santiye.Ad))
        //    .ReverseMap();
        CreateMap<TalepFilterListVM, GetTalepFilterQueryResponse>()
            .ReverseMap();
        CreateMap<GetTalepDetailByIdQueryResponse, TalepFilterSingleVM>()
            .ReverseMap();
        CreateMap<GetTalepMalzemeByTalepIdCommandResponse, TalepMalzemeListVM>()
            .ReverseMap();
        CreateMap<TalepTeklifUpdateModel, UpdateTalepBySatisCommandRequest>()
            .ReverseMap();
        CreateMap<GetTalepsByTalepIdQueryResponse, TalepsByTalepIdVM>()
            .ReverseMap();
        CreateMap<GetTalepKontrolListQueryResponse, TalepsByTalepIdVM>()
            .ReverseMap();
        #endregion

        #region Talep Malzeme
        CreateMap<CreateTalepMalzemeRequest, TalepMalzeme>()
            .ReverseMap();
        CreateMap<UpdateTalepMalzemeCommandRequest, TalepMalzeme>()
            .ReverseMap();
        #endregion

        #region Teklif
        CreateMap<TalepTeklifSingleVM, GetTalepByTedarikciQueryResponse>()
            .ReverseMap();
        CreateMap<TalepTeklifCreateModel, CreateTalepTeklifCommandRequest>()
            .ReverseMap();
        CreateMap<GetTeklifTalepFilterQueryResponse, TalepTeklifListVM>()
            .ReverseMap();
        CreateMap<GetTalepTeklifCompareQueryResponse, TalepTeklifKarsilastirmaVM>()
            .ReverseMap();
        CreateMap<GetTalepTeklifMalzemeDetayQueryResponse, TalepTeklifKarsilastirmaDetayVM>()
            .ReverseMap();
        CreateMap<GetSelectTalepTeklifQueryResponse, TalepTeklifSelectVM>()
            .ReverseMap();
        CreateMap<GetTalepTeklifResumeQueryResponse, TalepTeklifCheckVM>()
            .ReverseMap();
        CreateMap<GetTalepTeklifDetayQueryResponse, TalepTeklifSantiyeKontrolVM>()
            .ReverseMap();
        #endregion

        #region TalepMalzemeDetayYorum
        CreateMap<GetTalepMalzemeDetayYorumsByIdQueryResponse, TalepMalzemeDetayYorumListVM>()
            .ReverseMap();
        CreateMap<CreateTalepMalzemeDetayYorumCommandRequest, TalepMalzemeDetayYorum>()
            .ReverseMap();
        #endregion

        #region TalepGider
        CreateMap<CreateOrUpdateTalepGiderCommandRequest, TalepGider>()
            .ReverseMap();
        CreateMap<GetTalepGiderFilterQueryResponse, TalepGider>()
            .ReverseMap();
        #endregion
        #region Talep Detay
        CreateMap<GetTalepDetayByTalepIdQueryResponse, TalepDetayListVM>()
            .ReverseMap();
        #endregion
        #region SiparisTalepTeklif
        CreateMap<SiparisTalepTeklif, CreateOrUpdateSTTCommandRequest>()
            .ReverseMap();
        CreateMap<GetSTTByIrsaliyeNoQueryResponse, SiparisTalepTeklif>()
            .ReverseMap();
        CreateMap<GetSTTFilterQueryResponse, SiparisTalepTeklifListDTO>()
            .ReverseMap();
        CreateMap<GetSTTListFilterQueryResponse, SiparisTalepTeklifKontrolListDTO>()
            .ReverseMap();
        #endregion

        #region UserNot
        CreateMap<CreateUserNotCommandRequest, UserNot>()
            .ReverseMap();
        CreateMap<GetUserNotsQueryResponse, UserNot>()
            .ReverseMap();
        #endregion
        #region TalepTeklif
        CreateMap<GetTalepTeklifByTedarikciQueryResponse, TalepTeklifByTedarikciVM>()
            .ReverseMap();
        CreateMap<GetTalepTeklifDokumansByTedarikciQueryResponse, TalepTeklifsByTedarikciVM>()
            .ReverseMap();
        #endregion
        #region Dashboard
        CreateMap<GetDashboardByTalepQueryResponse, TalepDashboardVM>()
            .ReverseMap();
        #endregion
        #region TedarikciDokuman
        CreateMap<CreateTedarikciDokumanCommandRequest, TedarikciDokuman>()
            .ReverseMap();
        CreateMap<GetTedarikciDokumanFiltersQueryResponse, TedarikciDokumanListDTO>()
            .ReverseMap();
        #endregion
        #region Idare
        CreateMap<CreateIdareCommandRequest, Idare>()
            .ReverseMap();
        CreateMap<UpdateIdareCommandRequest, Idare>()
            .ReverseMap();
        CreateMap<GetIdareByIdQueryResponse, Idare>()
            .ReverseMap();
        CreateMap<GetIdareFilterQueryResponse, Idare>()
            .ReverseMap();
        #endregion
        CreateMap<GetTMDKFilterQueryResponse, TalepMalzemeDetayKontrolListDTO>()
            .ReverseMap();
        CreateMap<GetTalepTeklifDokumansByTalepTeklifIdQueryResponse, TalepTekliByIdfDokumansListVM>()
            .ReverseMap();
        CreateMap<GetTalepDokumanByTalepIdQueryResponse, TalepDokumanByTalepListDTO>()
            .ReverseMap();
        CreateMap<GetTMDYorumsByTalepMalzemeIdResponse, TalepMalzemeDetayYorumControlVM>()
            .ReverseMap();

        CreateMap<GetTedarikciDokumanByYetkiliQueryResponse, UserListVM>()
            .ReverseMap();

        CreateMap<GetMalzemeFilterByKategoriQueryResponse, Malzeme>()
            .ReverseMap();



        #region Teknik Ofis


        #region Il
        CreateMap<CreateIlCommandRequest, Il>();
        CreateMap<UpdateIlCommandRequest, Il>();
        CreateMap<Il, IlListVM>()
            .ForMember(dest => dest.IlceCount, opt => opt.MapFrom(src => src.Ilces != null ? src.Ilces.Count : 0));
        CreateMap<Il, IlDropdownVM>();
        CreateMap<IlDropdownVM, GetIlsDropdownQueryResponse>().ReverseMap();
        #endregion

        #region Ilce
        CreateMap<CreateIlceCommandRequest, Ilce>();
        CreateMap<UpdateIlceCommandRequest, Ilce>();
        CreateMap<Ilce, IlceListVM>()
            .ForMember(dest => dest.SehirName, opt => opt.MapFrom(src => src.Sehir != null ? src.Sehir.SehirName : ""));
        CreateMap<Ilce, IlceDropdownVM>();
        CreateMap<IlceDropdownVM, GetIlcesBySehirIdQueryResponse>().ReverseMap();
        #endregion

        #region  Musteri Mappings
        CreateMap<Musteri, MusteriListVM>()
            .ForMember(dest => dest.EnumMusteriTurAd, opt => opt.MapFrom(src => src.EnumMusteriTur.ToString()))
            .ForMember(dest => dest.IlAd, opt => opt.MapFrom(src =>
                src.IlNavigation != null ? src.IlNavigation.SehirName : src.Il))
            .ForMember(dest => dest.IlceAd, opt => opt.MapFrom(src =>
                src.IlceNavigation != null ? src.IlceNavigation.IlceName : src.Ilce));

        CreateMap<MusteriDropdownVM, GetMusterisDropdownQueryResponse>().ReverseMap();

        CreateMap<MusteriCreateModel, Musteri>()
            .ForMember(dest => dest.IlId, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() == "türkiye" || src.Ulke.ToLower() == "turkey" ? src.IlId : null))
            .ForMember(dest => dest.IlceId, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() == "türkiye" || src.Ulke.ToLower() == "turkey" ? src.IlceId : null))
            .ForMember(dest => dest.Il, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() != "türkiye" && src.Ulke.ToLower() != "turkey" ? src.Il : null))
            .ForMember(dest => dest.Ilce, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() != "türkiye" && src.Ulke.ToLower() != "turkey" ? src.Ilce : null));

        CreateMap<MusteriUpdateModel, Musteri>()
            .ForMember(dest => dest.IlId, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() == "türkiye" || src.Ulke.ToLower() == "turkey" ? src.IlId : null))
            .ForMember(dest => dest.IlceId, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() == "türkiye" || src.Ulke.ToLower() == "turkey" ? src.IlceId : null))
            .ForMember(dest => dest.Il, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() != "türkiye" && src.Ulke.ToLower() != "turkey" ? src.Il : null))
            .ForMember(dest => dest.Ilce, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() != "türkiye" && src.Ulke.ToLower() != "turkey" ? src.Ilce : null));

        CreateMap<CreateMusteriCommandRequest, Musteri>()
            .ForMember(dest => dest.IlId, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() == "türkiye" || src.Ulke.ToLower() == "turkey" ? src.IlId : null))
            .ForMember(dest => dest.IlceId, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() == "türkiye" || src.Ulke.ToLower() == "turkey" ? src.IlceId : null))
            .ForMember(dest => dest.Il, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() != "türkiye" && src.Ulke.ToLower() != "turkey" ? src.Il : null))
            .ForMember(dest => dest.Ilce, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() != "türkiye" && src.Ulke.ToLower() != "turkey" ? src.Ilce : null));

        CreateMap<UpdateMusteriCommandRequest, Musteri>()
            .ForMember(dest => dest.IlId, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() == "türkiye" || src.Ulke.ToLower() == "turkey" ? src.IlId : null))
            .ForMember(dest => dest.IlceId, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() == "türkiye" || src.Ulke.ToLower() == "turkey" ? src.IlceId : null))
            .ForMember(dest => dest.Il, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() != "türkiye" && src.Ulke.ToLower() != "turkey" ? src.Il : null))
            .ForMember(dest => dest.Ilce, opt => opt.MapFrom(src =>
                src.Ulke.ToLower() != "türkiye" && src.Ulke.ToLower() != "turkey" ? src.Ilce : null));

        CreateMap<Musteri, GetMusteriByIdQueryResponse>()
            .ForMember(dest => dest.IlId, opt => opt.MapFrom(src => src.IlId))
            .ForMember(dest => dest.IlceId, opt => opt.MapFrom(src => src.IlceId))
            .ForMember(dest => dest.Il, opt => opt.MapFrom(src => src.Il))
            .ForMember(dest => dest.Ilce, opt => opt.MapFrom(src => src.Ilce));

        //  MAPPING FOR MUSTERI YETKILI KISI
        CreateMap<MusteriYetkiliKisi, GetMusteriYetkiliKisisByMusteriIdQueryResponse>().ReverseMap();
        CreateMap<CreateMusteriYetkiliKisiCommandRequest, MusteriYetkiliKisi>().ReverseMap();
        CreateMap<UpdateMusteriYetkiliKisiCommandRequest, MusteriYetkiliKisi>().ReverseMap();
        #endregion

        #region Proje
        CreateMap<Proje, ProjeListVM>()
            .ForMember(dest => dest.MusteriUnvan, opt => opt.MapFrom(src => src.Musteri != null ? src.Musteri.Unvan : ""))
            .ForMember(dest => dest.SirketAd, opt => opt.MapFrom(src => src.Sirket != null ? src.Sirket.Ad : ""))
            .ForMember(dest => dest.SantiyeAd, opt => opt.MapFrom(src => src.Santiye != null ? src.Santiye.Ad : ""))
            .ForMember(dest => dest.EnumProjeDurumAd, opt => opt.MapFrom(src => GetProjeDurumDisplayName(src.EnumProjeDurum)));

        CreateMap<Proje, ProjeDetailVM>()
            .ForMember(dest => dest.MusteriUnvan, opt => opt.MapFrom(src => src.Musteri != null ? src.Musteri.Unvan : ""))
            .ForMember(dest => dest.SirketAd, opt => opt.MapFrom(src => src.Sirket != null ? src.Sirket.Ad : ""))
            .ForMember(dest => dest.SantiyeAd, opt => opt.MapFrom(src => src.Santiye != null ? src.Santiye.Ad : ""))
            .ForMember(dest => dest.EnumProjeDurumAd, opt => opt.MapFrom(src => GetProjeDurumDisplayName(src.EnumProjeDurum)))
            .ForMember(dest => dest.ProjeOnays, opt => opt.Ignore()) // Will be set manually in handler
            .ForMember(dest => dest.ProjeYetkiliKisis, opt => opt.Ignore()); // Will be set manually in handler

        CreateMap<ProjeCreateModel, Proje>()
            .ForMember(dest => dest.SantiyeId, opt => opt.MapFrom(src => (long?)null)); // Always set to null

        CreateMap<ProjeUpdateModel, Proje>()
            .ForMember(dest => dest.SantiyeId, opt => opt.MapFrom(src => (long?)null)); // Always set to null

        CreateMap<CreateProjeCommandRequest, Proje>()
            .ForMember(dest => dest.SantiyeId, opt => opt.MapFrom(src => (long?)null)); // Always set to null

        CreateMap<UpdateProjeCommandRequest, Proje>()
            .ForMember(dest => dest.SantiyeId, opt => opt.MapFrom(src => (long?)null)); // Always set to null
        #endregion

        #region ProjeOnay 
        CreateMap<ProjeOnay, ProjeOnayVM>()
            .ForMember(dest => dest.OnaylayanAdSoyad, opt => opt.MapFrom(src => src.Onaylayan != null ? src.Onaylayan.AdSoyad : ""))
            .ForMember(dest => dest.EnumProjeOnayDurumuAd, opt => opt.MapFrom(src => GetProjeOnayDurumDisplayName(src.EnumProjeOnayDurumu)))
            .ForMember(dest => dest.EnumProjeOnayTuruAd, opt => opt.MapFrom(src => GetProjeOnayTuruDisplayName(src.EnumProjeOnayTuru)));
        #endregion

        #region ProjeYetkiliKisi 
        CreateMap<ProjeYetkiliKisi, ProjeYetkiliKisiVM>()
            .ForMember(dest => dest.UserAdSoyad, opt => opt.MapFrom(src => src.User != null ? src.User.AdSoyad : ""))
            .ForMember(dest => dest.EnumProjeRoluAd, opt => opt.MapFrom(src => GetProjeRoluDisplayName(src.EnumProjeRolu)));

        CreateMap<ProjeYetkiliKisiCreateModel, ProjeYetkiliKisi>();
        CreateMap<ProjeYetkiliKisiUpdateModel, ProjeYetkiliKisi>();
        CreateMap<CreateProjeYetkiliKisiCommandRequest, ProjeYetkiliKisi>();
        CreateMap<UpdateProjeYetkiliKisiCommandRequest, ProjeYetkiliKisi>();
        #endregion


        #region Ihale 
        CreateMap<Ihale, IhaleListVM>()
            .ForMember(dest => dest.ProjeAdi, opt => opt.MapFrom(src => src.Proje != null ? src.Proje.ProjeAdi : ""))
            .ForMember(dest => dest.EnumSozlesmeTuruAd, opt => opt.MapFrom(src => src.EnumSozlesmeTuru.ToString()))
            .ForMember(dest => dest.EnumDovizTuruAd, opt => opt.MapFrom(src => src.EnumDovizTuru.ToString()))
            .ForMember(dest => dest.EnumFiyatFarkiAd, opt => opt.MapFrom(src => src.EnumFiyatFarki.ToString()))
            .ForMember(dest => dest.EnumAvansDurumuAd, opt => opt.MapFrom(src => src.EnumAvansDurumu.ToString()))
            .ForMember(dest => dest.EnumOrtakDurumuAd, opt => opt.MapFrom(src => src.EnumOrtakDurumu.ToString()));

        CreateMap<Ihale, IhaleDetailVM>()
            .IncludeBase<Ihale, IhaleListVM>()
            .ForMember(dest => dest.Dokumanlar, opt => opt.Ignore());

        CreateMap<IhaleCreateModel, Ihale>();
        CreateMap<IhaleUpdateModel, Ihale>();
        CreateMap<CreateIhaleCommandRequest, Ihale>();
        CreateMap<UpdateIhaleCommandRequest, Ihale>();

        CreateMap<IhaleDokuman, IhaleDokumanVM>()
            .ForMember(dest => dest.DokumanAdi, opt => opt.MapFrom(src => src.Dokuman != null ? src.Dokuman.Ad : ""))
            .ForMember(dest => dest.DokumanYolu, opt => opt.MapFrom(src => ""))
            .ForMember(dest => dest.EnumIhaleDokumanTuruAd, opt => opt.MapFrom(src => src.EnumIhaleDokumanTuru.ToString()));
        #endregion

        #region YaklasikMaliyet
        CreateMap<YaklasikMaliyet, YaklasikMaliyetListVM>()
            .ForMember(dest => dest.ProjeAdi, opt => opt.MapFrom(src => src.Proje != null ? src.Proje.ProjeAdi : ""));

        CreateMap<YaklasikMaliyet, YaklasikMaliyetDetailVM>()
            .IncludeBase<YaklasikMaliyet, YaklasikMaliyetListVM>()
            .ForMember(dest => dest.PozMetrajlar, opt => opt.Ignore())
            .ForMember(dest => dest.DigerGiderler, opt => opt.Ignore());

        CreateMap<YaklasikMaliyetCreateModel, YaklasikMaliyet>()
            .ForMember(dest => dest.Ad, opt => opt.MapFrom(src => src.Ad ?? ""))
            .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama ?? ""));

        CreateMap<YaklasikMaliyetUpdateModel, YaklasikMaliyet>()
            .ForMember(dest => dest.Ad, opt => opt.MapFrom(src => src.Ad ?? ""))
            .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama ?? ""));

        CreateMap<CreateYaklasikMaliyetCommandRequest, YaklasikMaliyet>()
            .ForMember(dest => dest.Ad, opt => opt.MapFrom(src => src.Ad ?? ""))
            .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama ?? ""));

        CreateMap<UpdateYaklasikMaliyetCommandRequest, YaklasikMaliyet>()
            .ForMember(dest => dest.Ad, opt => opt.MapFrom(src => src.Ad ?? ""))
            .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama ?? ""));
        #endregion

        #region IsGrubu 
        // Basic CRUD mappings
        CreateMap<CreateIsGrubuCommandRequest, IsGrubu>();
        CreateMap<UpdateIsGrubuCommandRequest, IsGrubu>();

        // Entity to ViewModel mappings
        CreateMap<IsGrubu, IsGrubuListVM>()
            .ForMember(f => f.ProjeAdi, opt => opt.MapFrom(m => m.Proje != null ? m.Proje.ProjeAdi : ""))
            .ForMember(f => f.ParentAd, opt => opt.MapFrom(m => m.Parent != null ? m.Parent.Ad : ""))
            .ForMember(f => f.PozSayisi, opt => opt.MapFrom(m => m.Pozs != null ? m.Pozs.Count(p => p.Durum == CommonStatus.Active) : 0));

        CreateMap<IsGrubu, IsGrubuTreeVM>()
            .ForMember(f => f.PozSayisi, opt => opt.MapFrom(m => m.Pozs != null ? m.Pozs.Count(p => p.Durum == CommonStatus.Active) : 0));

        CreateMap<IsGrubu, IsGrubuDropdownVM>();

        CreateMap<IsGrubu, IsGrubuEnhancedTreeVM>()
            .ForMember(f => f.DirectPozSayisi, opt => opt.Ignore())
            .ForMember(f => f.TotalChildrenCount, opt => opt.Ignore())
            .ForMember(f => f.PozSayisi, opt => opt.MapFrom(m => m.Pozs != null ? m.Pozs.Count(p => p.Durum == CommonStatus.Active) : 0))
            .ForMember(f => f.IsExpanded, opt => opt.MapFrom(src => false))
            .ForMember(f => f.IsSelected, opt => opt.MapFrom(src => false))
            .ForMember(f => f.CanEdit, opt => opt.MapFrom(src => true))
            .ForMember(f => f.CanDelete, opt => opt.Ignore())
            .ForMember(f => f.CanAddChild, opt => opt.MapFrom(src => true));

        // DTO mappings
        CreateMap<IsGrubuCreateModel, IsGrubu>();
        CreateMap<IsGrubuUpdateModel, IsGrubu>();

        // Tree node mappings
        CreateMap<IsGrubuTreeCreateNode, IsGrubu>()
            .ForMember(dest => dest.Children, opt => opt.Ignore())
            .ForMember(dest => dest.Pozs, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore())
            .ForMember(dest => dest.Proje, opt => opt.Ignore());

        // Filter mappings
        CreateMap<GetIsGrubuFilterQueryRequest, IsGrubuFilterRequest>();
        CreateMap<GetIsGrubuFilterQueryResponse, IsGrubuFilterResponse>();

        // THAT'S IT - NO MORE MAPPINGS NEEDED
        #endregion



        #region PozMetraj Mappings
        CreateMap<PozMetraj, PozMetrajVM>()
            .ForMember(dest => dest.EnumPozMetrajTuru, opt => opt.MapFrom(src => src.EnumPozMetrajTuru))
            .ForMember(dest => dest.EnumPozMetrajTuruAd, opt => opt.MapFrom(src => GetPozMetrajTuruDisplayName(src.EnumPozMetrajTuru)))
            .ForMember(dest => dest.YaklasikMaliyetId, opt => opt.MapFrom(src => src.YaklasikMaliyetId))
            .ForMember(dest => dest.AltYukleniciSozlesmeId, opt => opt.MapFrom(src => src.AltYukleniciSozlesmeId))
            .ForMember(dest => dest.AltYukleniciSozlesmeNumarasi, opt => opt.MapFrom(src => src.AltYukleniciSozlesme != null ? src.AltYukleniciSozlesme.SozlesmeNumarasi : ""))
            .ForMember(dest => dest.TedarikciAd, opt => opt.MapFrom(src => src.AltYukleniciSozlesme != null && src.AltYukleniciSozlesme.Tedarikci != null ? src.AltYukleniciSozlesme.Tedarikci.Ad : ""))
            .ForMember(dest => dest.EnumBirimAd, opt => opt.MapFrom(src => src.EnumBirim.ToString()))
            .ForMember(dest => dest.PozNo, opt => opt.MapFrom(src => src.PozNo ?? ""))
            .ForMember(dest => dest.ImalatinCinsi, opt => opt.MapFrom(src => src.ImalatinCinsi ?? ""))
            .ForMember(dest => dest.Mahal, opt => opt.MapFrom(src => src.Mahal ?? ""))
            .ForMember(dest => dest.IsGrubuAd, opt => opt.MapFrom(src => src.IsGrubu != null ? src.IsGrubu.Ad : ""))
            .ForMember(dest => dest.IsGrubuFullPath, opt => opt.MapFrom(src => src.IsGrubu != null ? src.IsGrubu.FullPath : ""))
            .ForMember(dest => dest.PozId, opt => opt.MapFrom(src => src.PozId))
            .ForMember(dest => dest.IsGrubuId, opt => opt.MapFrom(src => src.IsGrubuId))
            .ForMember(dest => dest.EnumBirim, opt => opt.MapFrom(src => src.EnumBirim))
            .ForMember(dest => dest.Miktar, opt => opt.MapFrom(src => src.Miktar))
            .ForMember(dest => dest.BirimFiyat, opt => opt.MapFrom(src => src.BirimFiyat))
            .ForMember(dest => dest.IsElleGiris, opt => opt.MapFrom(src => src.IsElleGiris))
            .ForMember(dest => dest.SecilenFiyat, opt => opt.MapFrom(src => src.SecilenFiyat ?? 0m))
            .ForMember(dest => dest.SatinalmaIscilik, opt => opt.MapFrom(src => src.SatinalmaIscilik ?? 0m))
            .ForMember(dest => dest.SatinalmaNakliye, opt => opt.MapFrom(src => src.SatinalmaNakliye ?? 0m))
            .ForMember(dest => dest.SatinalmaMontaj, opt => opt.MapFrom(src => src.SatinalmaMontaj ?? 0m))
            .ForMember(dest => dest.SatinalmaToplamFiyat, opt => opt.MapFrom(src => src.SatinalmaToplamFiyat ?? 0m))
            .ForMember(dest => dest.IscilikNakliyeMontaj, opt => opt.MapFrom(src => src.IscilikNakliyeMontaj ?? 0m))
            .ForMember(dest => dest.Malzeme, opt => opt.MapFrom(src => src.Malzeme ?? 0m))
            .ForMember(dest => dest.ToplamYaklasikMaliyet, opt => opt.MapFrom(src => src.ToplamYaklasikMaliyet ?? 0m))
            .ForMember(dest => dest.ToplamHamMaliyet, opt => opt.MapFrom(src => src.ToplamHamMaliyet ?? 0m))
            .ForMember(dest => dest.MuteahhitKari, opt => opt.MapFrom(src => src.MuteahhitKari ?? 0m))
            .ForMember(dest => dest.ToplamHamMaliyetWithKar, opt => opt.MapFrom(src => src.ToplamHamMaliyetWithKar ?? 0m))
            .ForMember(dest => dest.TalepId, opt => opt.MapFrom(src => src.TalepId))
            .ForMember(dest => dest.IsSatinalmaGonderildi, opt => opt.MapFrom(src => src.IsSatinalmaGonderildi));
        // REMOVED: ToplamTutar mapping - NO LONGER EXISTS!

        CreateMap<PozMetrajCreateModel, PozMetraj>()
            .ForMember(dest => dest.EnumPozMetrajTuru, opt => opt.MapFrom(src => src.EnumPozMetrajTuru))
            .ForMember(dest => dest.YaklasikMaliyetId, opt => opt.MapFrom(src => src.YaklasikMaliyetId))
            .ForMember(dest => dest.AltYukleniciSozlesmeId, opt => opt.MapFrom(src => src.AltYukleniciSozlesmeId))
            .ForMember(dest => dest.PozId, opt => opt.MapFrom(src => src.PozId))
            .ForMember(dest => dest.IsGrubuId, opt => opt.MapFrom(src => src.IsGrubuId))
            .ForMember(dest => dest.PozNo, opt => opt.MapFrom(src => src.PozNo ?? ""))
            .ForMember(dest => dest.ImalatinCinsi, opt => opt.MapFrom(src => src.ImalatinCinsi ?? ""))
            .ForMember(dest => dest.EnumBirim, opt => opt.MapFrom(src => src.EnumBirim))
            .ForMember(dest => dest.Miktar, opt => opt.MapFrom(src => src.Miktar))
            .ForMember(dest => dest.BirimFiyat, opt => opt.MapFrom(src => src.BirimFiyat))
            .ForMember(dest => dest.IsElleGiris, opt => opt.MapFrom(src => src.IsElleGiris))
            .ForMember(dest => dest.Mahal, opt => opt.MapFrom(src => src.Mahal ?? ""))
            .ForMember(dest => dest.IscilikNakliyeMontaj, opt => opt.MapFrom(src => src.IscilikNakliyeMontaj))
            .ForMember(dest => dest.Malzeme, opt => opt.MapFrom(src => src.Malzeme));

        CreateMap<PozMetrajUpdateModel, PozMetraj>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.EnumPozMetrajTuru, opt => opt.MapFrom(src => src.EnumPozMetrajTuru))
            .ForMember(dest => dest.YaklasikMaliyetId, opt => opt.MapFrom(src => src.YaklasikMaliyetId))
            .ForMember(dest => dest.AltYukleniciSozlesmeId, opt => opt.MapFrom(src => src.AltYukleniciSozlesmeId))
            .ForMember(dest => dest.PozId, opt => opt.MapFrom(src => src.PozId))
            .ForMember(dest => dest.IsGrubuId, opt => opt.MapFrom(src => src.IsGrubuId))
            .ForMember(dest => dest.PozNo, opt => opt.MapFrom(src => src.PozNo ?? ""))
            .ForMember(dest => dest.ImalatinCinsi, opt => opt.MapFrom(src => src.ImalatinCinsi ?? ""))
            .ForMember(dest => dest.EnumBirim, opt => opt.MapFrom(src => src.EnumBirim))
            .ForMember(dest => dest.Miktar, opt => opt.MapFrom(src => src.Miktar))
            .ForMember(dest => dest.BirimFiyat, opt => opt.MapFrom(src => src.BirimFiyat))
            .ForMember(dest => dest.IsElleGiris, opt => opt.MapFrom(src => src.IsElleGiris))
            .ForMember(dest => dest.Mahal, opt => opt.MapFrom(src => src.Mahal ?? ""))
            .ForMember(dest => dest.SecilenFiyat, opt => opt.MapFrom(src => src.SecilenFiyat))
            .ForMember(dest => dest.SatinalmaIscilik, opt => opt.MapFrom(src => src.SatinalmaIscilik))
            .ForMember(dest => dest.SatinalmaNakliye, opt => opt.MapFrom(src => src.SatinalmaNakliye))
            .ForMember(dest => dest.SatinalmaMontaj, opt => opt.MapFrom(src => src.SatinalmaMontaj))
            .ForMember(dest => dest.SatinalmaToplamFiyat, opt => opt.MapFrom(src => src.SatinalmaToplamFiyat))
            .ForMember(dest => dest.IscilikNakliyeMontaj, opt => opt.MapFrom(src => src.IscilikNakliyeMontaj))
            .ForMember(dest => dest.Malzeme, opt => opt.MapFrom(src => src.Malzeme));

        CreateMap<CreatePozMetrajCommandRequest, PozMetraj>()
            .ForMember(dest => dest.EnumPozMetrajTuru, opt => opt.MapFrom(src => src.EnumPozMetrajTuru))
            .ForMember(dest => dest.YaklasikMaliyetId, opt => opt.MapFrom(src => src.YaklasikMaliyetId))
            .ForMember(dest => dest.AltYukleniciSozlesmeId, opt => opt.MapFrom(src => src.AltYukleniciSozlesmeId))
            .ForMember(dest => dest.PozId, opt => opt.MapFrom(src => src.PozId))
            .ForMember(dest => dest.IsGrubuId, opt => opt.MapFrom(src => src.IsGrubuId))
            .ForMember(dest => dest.PozNo, opt => opt.MapFrom(src => src.PozNo ?? ""))
            .ForMember(dest => dest.ImalatinCinsi, opt => opt.MapFrom(src => src.ImalatinCinsi ?? ""))
            .ForMember(dest => dest.EnumBirim, opt => opt.MapFrom(src => src.EnumBirim))
            .ForMember(dest => dest.Miktar, opt => opt.MapFrom(src => src.Miktar))
            .ForMember(dest => dest.BirimFiyat, opt => opt.MapFrom(src => src.BirimFiyat))
            .ForMember(dest => dest.IsElleGiris, opt => opt.MapFrom(src => src.IsElleGiris))
            .ForMember(dest => dest.Mahal, opt => opt.MapFrom(src => src.Mahal ?? ""))
            .ForMember(dest => dest.IscilikNakliyeMontaj, opt => opt.MapFrom(src => src.IscilikNakliyeMontaj))
            .ForMember(dest => dest.Malzeme, opt => opt.MapFrom(src => src.Malzeme));

        CreateMap<UpdatePozMetrajCommandRequest, PozMetraj>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.EnumPozMetrajTuru, opt => opt.MapFrom(src => src.EnumPozMetrajTuru))
            .ForMember(dest => dest.YaklasikMaliyetId, opt => opt.MapFrom(src => src.YaklasikMaliyetId))
            .ForMember(dest => dest.AltYukleniciSozlesmeId, opt => opt.MapFrom(src => src.AltYukleniciSozlesmeId))
            .ForMember(dest => dest.PozId, opt => opt.MapFrom(src => src.PozId))
            .ForMember(dest => dest.IsGrubuId, opt => opt.MapFrom(src => src.IsGrubuId))
            .ForMember(dest => dest.PozNo, opt => opt.MapFrom(src => src.PozNo ?? ""))
            .ForMember(dest => dest.ImalatinCinsi, opt => opt.MapFrom(src => src.ImalatinCinsi ?? ""))
            .ForMember(dest => dest.EnumBirim, opt => opt.MapFrom(src => src.EnumBirim))
            .ForMember(dest => dest.Miktar, opt => opt.MapFrom(src => src.Miktar))
            .ForMember(dest => dest.BirimFiyat, opt => opt.MapFrom(src => src.BirimFiyat))
            .ForMember(dest => dest.IsElleGiris, opt => opt.MapFrom(src => src.IsElleGiris))
            .ForMember(dest => dest.Mahal, opt => opt.MapFrom(src => src.Mahal ?? ""))
            .ForMember(dest => dest.SecilenFiyat, opt => opt.MapFrom(src =>
                src.SecilenFiyat.HasValue && src.SecilenFiyat > 0 ?
                src.SecilenFiyat : (src.BirimFiyat > 0 ? src.BirimFiyat : 1m)))
            .ForMember(dest => dest.SatinalmaIscilik, opt => opt.MapFrom(src => src.SatinalmaIscilik))
            .ForMember(dest => dest.SatinalmaNakliye, opt => opt.MapFrom(src => src.SatinalmaNakliye))
            .ForMember(dest => dest.SatinalmaMontaj, opt => opt.MapFrom(src => src.SatinalmaMontaj))
            .ForMember(dest => dest.SatinalmaToplamFiyat, opt => opt.MapFrom(src => src.SatinalmaToplamFiyat))
            .ForMember(dest => dest.IscilikNakliyeMontaj, opt => opt.MapFrom(src => src.IscilikNakliyeMontaj))
            .ForMember(dest => dest.Malzeme, opt => opt.MapFrom(src => src.Malzeme));

        CreateMap<PozMetraj, PozMetrajSatinalmaVM>()
            .ForMember(dest => dest.PozMetrajId, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.EnumPozMetrajTuru, opt => opt.MapFrom(src => src.EnumPozMetrajTuru))
            .ForMember(dest => dest.EnumPozMetrajTuruAd, opt => opt.MapFrom(src => GetPozMetrajTuruDisplayName(src.EnumPozMetrajTuru)))
            .ForMember(dest => dest.PozNo, opt => opt.MapFrom(src => src.PozNo ?? ""))
            .ForMember(dest => dest.ImalatinCinsi, opt => opt.MapFrom(src => src.ImalatinCinsi ?? ""))
            .ForMember(dest => dest.Mahal, opt => opt.MapFrom(src => src.Mahal ?? ""))
            .ForMember(dest => dest.IsGrubuId, opt => opt.MapFrom(src => src.IsGrubuId))
            .ForMember(dest => dest.IsGrubuAd, opt => opt.MapFrom(src => src.IsGrubu != null ? src.IsGrubu.Ad : ""))
            .ForMember(dest => dest.EnumBirim, opt => opt.MapFrom(src => src.EnumBirim))
            .ForMember(dest => dest.EnumBirimAd, opt => opt.MapFrom(src => src.EnumBirim.ToString()))
            .ForMember(dest => dest.Miktar, opt => opt.MapFrom(src => src.Miktar))
            .ForMember(dest => dest.BirimFiyat, opt => opt.MapFrom(src => src.BirimFiyat))
            .ForMember(dest => dest.TalepId, opt => opt.MapFrom(src => src.TalepId))
            .ForMember(dest => dest.IscilikNakliyeMontaj, opt => opt.MapFrom(src => src.IscilikNakliyeMontaj))
            .ForMember(dest => dest.Malzeme, opt => opt.MapFrom(src => src.Malzeme));
        #endregion



        // Update YaklasikMaliyet mappings to remove PozMetraj references
        #region YaklasikMaliyet (UPDATED - REMOVED POZMETRAJ MAPPINGS)
        CreateMap<YaklasikMaliyet, YaklasikMaliyetListVM>()
            .ForMember(dest => dest.ProjeAdi, opt => opt.MapFrom(src => src.Proje != null ? src.Proje.ProjeAdi : ""));

        CreateMap<YaklasikMaliyet, YaklasikMaliyetDetailVM>()
            .IncludeBase<YaklasikMaliyet, YaklasikMaliyetListVM>()
            .ForMember(dest => dest.DigerGiderler, opt => opt.Ignore()); // Will be set manually in handler

        CreateMap<YaklasikMaliyetCreateModel, YaklasikMaliyet>()
            .ForMember(dest => dest.Ad, opt => opt.MapFrom(src => src.Ad ?? ""))
            .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama ?? ""));

        CreateMap<YaklasikMaliyetUpdateModel, YaklasikMaliyet>()
            .ForMember(dest => dest.Ad, opt => opt.MapFrom(src => src.Ad ?? ""))
            .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama ?? ""));

        CreateMap<CreateYaklasikMaliyetCommandRequest, YaklasikMaliyet>()
            .ForMember(dest => dest.Ad, opt => opt.MapFrom(src => src.Ad ?? ""))
            .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama ?? ""));

        CreateMap<UpdateYaklasikMaliyetCommandRequest, YaklasikMaliyet>()
            .ForMember(dest => dest.Ad, opt => opt.MapFrom(src => src.Ad ?? ""))
            .ForMember(dest => dest.Aciklama, opt => opt.MapFrom(src => src.Aciklama ?? ""));
        #endregion

        #region PozMetrajHesaplama
        CreateMap<PozMetrajHesaplama, PozMetrajHesaplamaVM>()
            .ForMember(dest => dest.EklemeTarih, opt => opt.MapFrom(src => src.EklemeTarih))
            .ForMember(dest => dest.GuncellemeTarih, opt => opt.MapFrom(src => src.GuncellemeTarih))
            .ReverseMap();

        CreateMap<PozMetrajHesaplamaCreateModel, PozMetrajHesaplama>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Azi, opt => opt.Ignore()) // Calculated in service
            .ForMember(dest => dest.IsMinha, opt => opt.Ignore()) // Calculated in service
            .ForMember(dest => dest.Durum, opt => opt.Ignore())
            .ForMember(dest => dest.EklemeTarih, opt => opt.Ignore())
            .ForMember(dest => dest.GuncellemeTarih, opt => opt.Ignore())
            .ForMember(dest => dest.PozMetraj, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<PozMetrajHesaplamaUpdateModel, PozMetrajHesaplama>()
            .ForMember(dest => dest.Azi, opt => opt.Ignore()) // Calculated in service
            .ForMember(dest => dest.IsMinha, opt => opt.Ignore()) // Calculated in service
            .ForMember(dest => dest.Durum, opt => opt.Ignore())
            .ForMember(dest => dest.EklemeTarih, opt => opt.Ignore())
            .ForMember(dest => dest.GuncellemeTarih, opt => opt.Ignore())
            .ForMember(dest => dest.PozMetraj, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<CreatePozMetrajHesaplamaCommandRequest, PozMetrajHesaplamaCreateModel>()
            .ReverseMap();

        CreateMap<UpdatePozMetrajHesaplamaCommandRequest, PozMetrajHesaplamaUpdateModel>()
            .ReverseMap();

        CreateMap<PozMetrajHesaplamaItem, PozMetrajHesaplamaCreateModel>()
            .ForMember(dest => dest.PozMetrajId, opt => opt.Ignore()) // Set by parent
            .ReverseMap();

        CreateMap<BulkSavePozMetrajHesaplamaCommandRequest, BulkSavePozMetrajHesaplamaModel>()
            .ForMember(dest => dest.Hesaplamalar, opt => opt.MapFrom(src => src.Hesaplamalar.Select(h => new PozMetrajHesaplamaCreateModel
            {
                PozMetrajId = src.PozMetrajId,
                Aciklama = h.Aciklama,
                Adet = h.Adet,
                Boy = h.Boy,
                En = h.En,
                Yukseklik = h.Yukseklik,
                Sira = h.Sira
            }).ToList()));
        #endregion

        #region DigerGider
        CreateMap<DigerGider, DigerGiderVM>()
            .ForMember(dest => dest.EnumGiderTuruAd, opt => opt.MapFrom(src => src.EnumGiderTuru.ToString()))
            .ForMember(dest => dest.EnumBirimAd, opt => opt.MapFrom(src => src.EnumBirim.ToString()))
            .ForMember(dest => dest.GiderAdi, opt => opt.MapFrom(src => src.GiderAdi ?? ""))
            .ForMember(dest => dest.GiderKodu, opt => opt.MapFrom(src => src.GiderKodu ?? ""));

        CreateMap<DigerGiderCreateModel, DigerGider>()
            .ForMember(dest => dest.GiderAdi, opt => opt.MapFrom(src => src.GiderAdi ?? ""))
            .ForMember(dest => dest.GiderKodu, opt => opt.MapFrom(src => src.GiderKodu ?? ""));

        CreateMap<DigerGiderUpdateModel, DigerGider>()
            .ForMember(dest => dest.GiderAdi, opt => opt.MapFrom(src => src.GiderAdi ?? ""))
            .ForMember(dest => dest.GiderKodu, opt => opt.MapFrom(src => src.GiderKodu ?? ""));

        CreateMap<CreateDigerGiderCommandRequest, DigerGider>()
            .ForMember(dest => dest.GiderAdi, opt => opt.MapFrom(src => src.GiderAdi ?? ""))
            .ForMember(dest => dest.GiderKodu, opt => opt.MapFrom(src => src.GiderKodu ?? ""));

        CreateMap<UpdateDigerGiderCommandRequest, DigerGider>()
            .ForMember(dest => dest.GiderAdi, opt => opt.MapFrom(src => src.GiderAdi ?? ""))
            .ForMember(dest => dest.GiderKodu, opt => opt.MapFrom(src => src.GiderKodu ?? ""));
        #endregion

        #region Poz 
        CreateMap<Poz, PozListVM>()
            .ForMember(f => f.PozKitabiAd, opt => opt.MapFrom(m => m.PozKitabi != null ? m.PozKitabi.Ad : ""))
            .ForMember(f => f.IsGrubuAd, opt => opt.MapFrom(m => m.IsGrubu != null ? m.IsGrubu.Ad : ""))
            .ForMember(f => f.IsGrubuFullPath, opt => opt.MapFrom(m => m.IsGrubu != null ? m.IsGrubu.FullPath : ""))
            .ForMember(f => f.EnumBirimAd, opt => opt.MapFrom(m => m.EnumBirim.ToString()))
            .ReverseMap();

        CreateMap<PozCreateModel, Poz>();
        CreateMap<PozUpdateModel, Poz>();
        CreateMap<CreatePozCommandRequest, Poz>();
        CreateMap<UpdatePozCommandRequest, Poz>();

        // GetPozByKod specific mappings
        CreateMap<GetPozByKodQueryRequest, Poz>()
            .ForMember(dest => dest.PozNo, opt => opt.MapFrom(src => src.PozNo ?? ""))
            .ForMember(dest => dest.PozKitabiId, opt => opt.MapFrom(src => src.PozKitabiId ?? 0));

        CreateMap<Poz, GetPozByKodQueryResponse>()
            .ForMember(dest => dest.Poz, opt => opt.Ignore()) // Will be mapped separately in the handler
            .ForMember(dest => dest.IsFound, opt => opt.MapFrom(src => src != null))
            .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src != null ? "Poz başarıyla bulundu." : "Poz bulunamadı."));

        CreateMap<PozKitabi, PozKitabiListVM>()
            .ForMember(dest => dest.PozSayisi, opt => opt.MapFrom(src => src.Pozs != null ? src.Pozs.Count : 0));

        CreateMap<PozKitabiCreateModel, PozKitabi>();
        CreateMap<PozKitabiUpdateModel, PozKitabi>();
        CreateMap<CreatePozKitabiCommandRequest, PozKitabi>();
        CreateMap<UpdatePozKitabiCommandRequest, PozKitabi>();
        CreateMap<PozKitabi, GetPozKitabisQueryResponse>();

        #endregion


        #region Sozlesme - UPDATED MAPPINGS
        CreateMap<Sozlesme, SozlesmeListVM>()
            .ForMember(dest => dest.ProjeAdi, opt => opt.MapFrom(src => src.Proje != null ? src.Proje.ProjeAdi : ""))
            .ForMember(dest => dest.IsverenUnvan, opt => opt.MapFrom(src => src.Proje != null && src.Proje.Musteri != null ? src.Proje.Musteri.Unvan : ""))
            .ForMember(dest => dest.SirketAd, opt => opt.MapFrom(src => src.Sirket != null ? src.Sirket.Ad : ""))
            .ForMember(dest => dest.EnumSozlesmeTuruAd, opt => opt.MapFrom(src => src.EnumSozlesmeTuru.ToString()))
            .ForMember(dest => dest.EnumSozlesmeImzaDurumuAd, opt => opt.MapFrom(src => src.EnumSozlesmeImzaDurumu.ToString()))
            .ForMember(dest => dest.EnumOdemeSekliAd, opt => opt.MapFrom(src => src.EnumOdemeSekli.ToString()))
            .ForMember(dest => dest.EnumDovizTuruAd, opt => opt.MapFrom(src => src.EnumDovizTuru.ToString()))
            // UPDATED: Map calculated tax amounts
            .ForMember(dest => dest.DamgaVergisiTutari, opt => opt.MapFrom(src => src.DamgaVergisiTutari))
            .ForMember(dest => dest.KDVTevkifatiTutari, opt => opt.MapFrom(src => src.KDVTevkifatiTutari))
            .ForMember(dest => dest.StopajTutari, opt => opt.MapFrom(src => src.StopajTutari))
            .ForMember(dest => dest.ToplamKesintiler, opt => opt.MapFrom(src => src.ToplamKesintiler))
            .ForMember(dest => dest.NetOdenecekTutar, opt => opt.MapFrom(src => src.NetOdenecekTutar));

        CreateMap<Sozlesme, SozlesmeDetailVM>()
            .IncludeBase<Sozlesme, SozlesmeListVM>()
            .ForMember(dest => dest.EnumAvansTeminatTuruAd, opt => opt.MapFrom(src => src.EnumAvansTeminatTuru.ToString()))
            .ForMember(dest => dest.EnumKesinTeminatTuruAd, opt => opt.MapFrom(src => src.EnumKesinTeminatTuru.ToString()))
            // UPDATED: Map contractor information from Sirket
            .ForMember(dest => dest.YukleniciUnvan, opt => opt.MapFrom(src => src.YukleniciUnvan))
            .ForMember(dest => dest.YukleniciAdres, opt => opt.MapFrom(src => src.YukleniciAdres))
            .ForMember(dest => dest.YukleniciTelefon, opt => opt.MapFrom(src => src.YukleniciTelefon))
            .ForMember(dest => dest.YukleniciEmail, opt => opt.MapFrom(src => src.YukleniciEmail))
            .ForMember(dest => dest.YukleniciVergiNo, opt => opt.MapFrom(src => src.YukleniciVergiNo))
            .ForMember(dest => dest.YukleniciVergiDaire, opt => opt.MapFrom(src => src.YukleniciVergiDaire))
            .ForMember(dest => dest.YukleniciMersisNo, opt => opt.MapFrom(src => src.YukleniciMersisNo))
            .ForMember(dest => dest.Dokumanlar, opt => opt.Ignore())
            .ForMember(dest => dest.AltYukleniciSozlesmeler, opt => opt.Ignore());

        CreateMap<SozlesmeCreateModel, Sozlesme>()
            // UPDATED: SirketId is now required
            .ForMember(dest => dest.SirketId, opt => opt.MapFrom(src => src.SirketId));

        CreateMap<SozlesmeUpdateModel, Sozlesme>()
            // UPDATED: SirketId is now required
            .ForMember(dest => dest.SirketId, opt => opt.MapFrom(src => src.SirketId));

        CreateMap<CreateSozlesmeCommandRequest, Sozlesme>()
            // UPDATED: SirketId is now required
            .ForMember(dest => dest.SirketId, opt => opt.MapFrom(src => src.SirketId));

        CreateMap<UpdateSozlesmeCommandRequest, Sozlesme>()
            // UPDATED: SirketId is now required
            .ForMember(dest => dest.SirketId, opt => opt.MapFrom(src => src.SirketId));

        CreateMap<SozlesmeDokuman, SozlesmeDokumanVM>()
            .ForMember(dest => dest.DokumanAdi, opt => opt.MapFrom(src => src.Dokuman != null ? src.Dokuman.Ad : ""))
            .ForMember(dest => dest.DokumanYolu, opt => opt.MapFrom(src => ""))
            .ForMember(dest => dest.EnumSozlesmeDokumanTuruAd, opt => opt.MapFrom(src => src.EnumSozlesmeDokumanTuru.ToString()));
        #endregion
        #region AltYukleniciSozlesme 
        CreateMap<AltYukleniciSozlesme, AltYukleniciSozlesmeListVM>()
            .ForMember(dest => dest.TedarikciAd, opt => opt.MapFrom(src => src.Tedarikci != null ? src.Tedarikci.Ad : ""))
            .ForMember(dest => dest.EnumSozlesmeTuruAd, opt => opt.MapFrom(src => src.EnumSozlesmeTuru.ToString()))
            .ForMember(dest => dest.EnumSozlesmeImzaDurumuAd, opt => opt.MapFrom(src => src.EnumSozlesmeImzaDurumu.ToString()))
            .ForMember(dest => dest.EnumDovizTuruAd, opt => opt.MapFrom(src => src.EnumDovizTuru.ToString()))
            .ForMember(dest => dest.EnumOdemeSekliAd, opt => opt.MapFrom(src => src.EnumOdemeSekli.ToString()))
            .ForMember(dest => dest.EnumKesinTeminatTuruAd, opt => opt.MapFrom(src => src.EnumKesinTeminatTuru.ToString()))
            .ForMember(dest => dest.EnumAvansTeminatTuruAd, opt => opt.MapFrom(src => src.EnumAvansTeminatTuru.ToString()))
            .ForMember(dest => dest.AtananPozSayisi, opt => opt.MapFrom(src => src.AltYukleniciPozAtamas != null ? src.AltYukleniciPozAtamas.Count : 0))
            .ForMember(dest => dest.AnaSozlesmeNumarasi, opt => opt.MapFrom(src => src.Sozlesme != null ? src.Sozlesme.SozlesmeNumarasi : ""))
            .ForMember(dest => dest.ProjeAdi, opt => opt.MapFrom(src => src.Sozlesme != null && src.Sozlesme.Proje != null ? src.Sozlesme.Proje.ProjeAdi : ""));

        CreateMap<AltYukleniciSozlesmeCreateModel, AltYukleniciSozlesme>();
        CreateMap<AltYukleniciSozlesmeUpdateModel, AltYukleniciSozlesme>();
        CreateMap<CreateAltYukleniciSozlesmeCommandRequest, AltYukleniciSozlesme>();
        CreateMap<UpdateAltYukleniciSozlesmeCommandRequest, AltYukleniciSozlesme>();

        CreateMap<AltYukleniciPozAtama, AltYukleniciPozAtamaListVM>()
            .ForMember(dest => dest.PozNo, opt => opt.MapFrom(src => src.PozMetraj != null ? src.PozMetraj.PozNo : ""))
            .ForMember(dest => dest.ImalatinCinsi, opt => opt.MapFrom(src => src.PozMetraj != null ? src.PozMetraj.ImalatinCinsi : ""))
            .ForMember(dest => dest.Mahal, opt => opt.MapFrom(src => src.PozMetraj != null ? src.PozMetraj.Mahal : ""))
            .ForMember(dest => dest.EnumBirim, opt => opt.MapFrom(src => src.PozMetraj != null ? src.PozMetraj.EnumBirim : EnumBirim.adet))
            .ForMember(dest => dest.EnumBirimAd, opt => opt.MapFrom(src => src.PozMetraj != null ? src.PozMetraj.EnumBirim.ToString() : ""))
            .ForMember(dest => dest.IsGrubuAd, opt => opt.MapFrom(src => src.IsGrubu != null ? src.IsGrubu.Ad : ""))
            .ForMember(dest => dest.IsGrubuFullPath, opt => opt.MapFrom(src => src.IsGrubu != null ? src.IsGrubu.FullPath : ""));
        #endregion


        #region ProjeDokuman
        CreateMap<ProjeDokuman, DokumanVM>()
            .ForMember(dest => dest.DokumanAdi, opt => opt.MapFrom(src => src.Dokuman != null ? src.Dokuman.Ad : ""))
            .ForMember(dest => dest.DokumanYolu, opt => opt.MapFrom(src => src.KlasorYolu))
            .ForMember(dest => dest.DokumanTuru, opt => opt.MapFrom(src => src.EnumProjeDokumanTuru.ToString()))
            .ForMember(dest => dest.EkleyenAdSoyad, opt => opt.MapFrom(src => ""));

        #endregion

        #endregion
    }

    // Helper methods for enum display names (FIXED AND ENHANCED)
    private static string GetProjeDurumDisplayName(EnumProjeDurum durum)
    {
        return durum switch
        {
            EnumProjeDurum.Taslak => "Taslak",
            EnumProjeDurum.OnayBekliyor => "Onay Bekliyor",
            EnumProjeDurum.BirimMuduruOnayBekliyor => "Teknik Ofis Müdürü Onayını Bekliyor",
            EnumProjeDurum.UstYonetimOnayBekliyor => "Üst Yönetim Onayı Bekliyor",
            EnumProjeDurum.Onaylandi => "Onaylandı",
            EnumProjeDurum.Reddedildi => "Reddedildi",
            EnumProjeDurum.Tamamlandi => "Tamamlandı",
            EnumProjeDurum.IptalEdildi => "İptal Edildi",
            _ => durum.ToString()
        };
    }

    private static string GetProjeOnayDurumDisplayName(EnumProjeOnayDurumu durum)
    {
        return durum switch
        {
            EnumProjeOnayDurumu.Bekliyor => "Bekliyor",
            EnumProjeOnayDurumu.Onaylandi => "Onaylandı",
            EnumProjeOnayDurumu.Reddedildi => "Reddedildi",
            _ => durum.ToString()
        };
    }

    private static string GetProjeOnayTuruDisplayName(EnumProjeOnayTuru turu)
    {
        return turu switch
        {
            EnumProjeOnayTuru.BirimMuduru => "İlgili Birim Müdürü",
            EnumProjeOnayTuru.UstYonetim => "Üst Yönetim",
            _ => turu.ToString()
        };
    }

    private static string GetProjeRoluDisplayName(EnumProjeRolu rol)
    {
        return rol switch
        {
            EnumProjeRolu.ProjeMuduru => "Proje Müdürü",
            EnumProjeRolu.TeknikOfisPersoneli => "Teknik Ofis Personeli",
            EnumProjeRolu.SahaMuhendisi => "Saha Mühendisi",
            EnumProjeRolu.TeknikIslerMuduru => "Teknik İşler Müdürü",
            EnumProjeRolu.IdariIslerYetkilisi => "İdari İşler Yetkilisi",
            _ => rol.ToString()
        };
    }

    private static string GetPozMetrajTuruDisplayName(EnumPozMetrajTuru turu)
    {
        return turu switch
        {
            EnumPozMetrajTuru.YaklasikMaliyet => "Yaklaşık Maliyet",
            EnumPozMetrajTuru.AltYukleniciSozlesme => "Alt Yüklenici Sözleşmesi",
            _ => turu.ToString()
        };
    }



}