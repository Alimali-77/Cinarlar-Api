// File: Bilicisoft.Ozerka.OfferApp.Persistance/Services/TedarikciService.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciKisis;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TedarikciService : ITedarikciService
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly ITedarikciReadRepository _tedarikciReadRepository;
        private readonly ITedarikciWriteRepository _tedarikciWriteRepository;
        private readonly ISirketTedarikciService _sirketTedarikciService;
        private readonly IUnitOfWork _unitOfWork;

        public TedarikciService(
            ITalepTeklifService talepTeklifService,
            ITedarikciReadRepository tedarikciReadRepository,
            ITedarikciWriteRepository tedarikciWriteRepository,
            ISirketTedarikciService sirketTedarikciService,
            IUnitOfWork unitOfWork)
        {
            _talepTeklifService = talepTeklifService;
            _tedarikciReadRepository = tedarikciReadRepository;
            _tedarikciWriteRepository = tedarikciWriteRepository;
            _sirketTedarikciService = sirketTedarikciService;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TalepTedarikciListVM>> GetTedarikcisByIdsAsync(List<long> tedarikcis)
        {
            var datas = await _tedarikciReadRepository.Query
                .AsNoTracking()
                .Where(x => tedarikcis.Any(a => a == x.Id))
                .Select(s => new TalepTedarikciListVM
                {
                    Id = s.Id,
                    Ad = s.Ad,
                    Email = s.Email,
                    TedarikciGuid = s.TedarikciGuid
                })
                .ToListAsync();
            return datas;
        }

        public async Task<TedarikciDetailVM> GetDetailByIdAsync(long tedarikciId, CancellationToken cancellationToken)
        {
            var data = await _tedarikciReadRepository.Query.AsNoTracking()
                .Where(x => x.Id == tedarikciId)
                .Include(i => i.TedarikciKisis)
                .ThenInclude(i => i.TedarikciSube)
                .Select(s => new TedarikciDetailVM
                {
                    Email = s.Email,
                    Telefon = s.Telefon,
                    VergiNumara = s.VergiNumara,
                    Kisis = s.TedarikciKisis
                    .OrderByDescending(o => o.EklemeTarih)
                    .Select(tk => new TedarikciKisiListVM
                    {
                        Id = tk.Id,
                        AdSoyad = tk.AdSoyad,
                        Email = tk.Email,
                        Telefon = tk.Telefon,
                        Gorev = tk.Gorev,
                        TedarikciSubeAd = tk.TedarikciSube.Ad
                    })
                    .Take(2)
                    .ToList()
                })
               .FirstOrDefaultAsync(cancellationToken);

            // Get associated companies
            data.AssociatedSirkets = await GetAssociatedSirketsAsync(tedarikciId, cancellationToken);

            return data;
        }

        public async Task<(bool result, long id)> CreateAsync(Tedarikci model, List<long>? sirketIds, CancellationToken cancellationToken)
        {
            var data = await _tedarikciWriteRepository.InsertAsync(model, cancellationToken);
            if (data.result)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // If sirketIds provided, create associations
                if (sirketIds != null && sirketIds.Any())
                {
                    await _sirketTedarikciService.CreateBulkAsync(data.entity.Id, false, sirketIds, cancellationToken);
                }
            }
            return (data.result, data.entity.Id);
        }

        public async Task<TedarikciSingleVM> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            TedarikciSingleVM? data = await _tedarikciReadRepository.Query
                .Where(x => x.Id == id)
                .Select(s => new TedarikciSingleVM
                {
                    Id = s.Id,
                    Aciklama = s.Aciklama,
                    Ad = s.Ad,
                    Adres = s.Adres,
                    Email = s.Email,
                    Iban = s.Iban,
                    Kod = s.Kod,
                    MerkezIl = s.MerkezIl,
                    Telefon = s.Telefon,
                    Unvan = s.Unvan,
                    VergiDaire = s.VergiDaire,
                    VergiNumara = s.VergiNumara,
                    TalepTeklifDashboard = new TedarikciSingleDashboardVM()
                }).FirstOrDefaultAsync();

            var _talepTeklif = await _talepTeklifService.GetInfoDashboardByTedarikciIdAsync(id);
            data.TalepTeklifDashboard = _talepTeklif;

            // Get associated companies
            data.AssociatedSirkets = await GetAssociatedSirketsAsync(id, cancellationToken);

            return data;
        }

        public async Task<(int totalCount, List<TedarikciListVM> datas)> GetFilterAsync(int page, int size, string? query, KategoriFilterSearchVM searchModel, long? sirketId, CancellationToken cancellationToken)
        {
            IQueryable<Tedarikci> queryFilter = _tedarikciReadRepository.Query.AsNoTracking();

            if (!query.IsNullOrEmpty())
                queryFilter = queryFilter.Where(x => x.Ad.ToLower().Contains(query.ToLower()));

            if (searchModel != null)
            {
                if (searchModel.Kategoris != null && searchModel.Kategoris.Count != 0)
                {
                    queryFilter = queryFilter.Include(i => i.TedarikciKategoris);
                    foreach (var item in searchModel.Kategoris)
                    {
                        queryFilter = queryFilter.Where(x => x.TedarikciKategoris.Any(tk => tk.KategoriId == item));
                    }
                }
                if (!searchModel.Ad.IsNullOrEmpty())
                    queryFilter = queryFilter.Where(x => x.Ad.ToLower().Contains(searchModel.Ad.ToLower()));
                if (!searchModel.Adres.IsNullOrEmpty())
                    queryFilter = queryFilter.Where(x => x.Adres.ToLower().Contains(searchModel.Adres.ToLower()));
            }

            // Filter by SirketId if provided
            if (sirketId.HasValue)
            {
                queryFilter = queryFilter.Include(i => i.SirketTedarikcis)
                    .Where(x => x.SirketTedarikcis.Any(st => st.SirketId == sirketId.Value));
            }

            int totalCount = await queryFilter.CountAsync();
            var query2 = queryFilter
                .OrderByDescending(o => o.EklemeTarih)
                .Skip(page * size)
                .Take(size)
                .Include(i => i.TedarikciKategoris)
                    .ThenInclude(i => i.Kategori)
                .Include(i => i.SirketTedarikcis);

            var datas = await query2
                .Select(s => new TedarikciListVM
                {
                    Id = s.Id,
                    Ad = s.Ad,
                    Adres = s.Adres,
                    Kod = s.Kod,
                    Puan = "0",
                    Durum = s.Durum,
                    Email = s.Email,
                    MerkezIl = s.MerkezIl,
                    GuncellemeTarih = s.GuncellemeTarih == null ? s.EklemeTarih : s.GuncellemeTarih,
                    Kategoris = s.TedarikciKategoris.Select(tk => new KategoriByTedarikciListVM
                    {
                        Id = tk.KategoriId,
                        Ad = tk.Kategori.Ad
                    }).ToList(),
                    SirketCount = s.SirketTedarikcis.Count
                })
                .ToListAsync();
            return (totalCount, datas);
        }

        public async Task<(int totalCount, List<TedarikciTalepListVM> datas)> GetFilterByKategoriAsync(int page, int size, List<long> kategoris, long? sirketId, CancellationToken cancellationToken)
        {
            IQueryable<Tedarikci> queryFilter = _tedarikciReadRepository.Query.AsNoTracking();

            foreach (var item in kategoris)
            {
                queryFilter = queryFilter.Where(x => x.TedarikciKategoris.Any(tk => tk.KategoriId == item));
            }

            // Filter by SirketId if provided
            if (sirketId.HasValue)
            {
                queryFilter = queryFilter.Include(i => i.SirketTedarikcis)
                    .Where(x => x.SirketTedarikcis.Any(st => st.SirketId == sirketId.Value));
            }

            int totalCount = await queryFilter.CountAsync();
            var datas = await queryFilter
                .OrderByDescending(o => o.EklemeTarih)
                .Skip(page * size)
                .Take(totalCount)
                .Include(i => i.TedarikciKategoris)
                    .ThenInclude(i => i.Kategori)
                .Include(i => i.SirketTedarikcis)
                .Select(s => new TedarikciTalepListVM
                {
                    Id = s.Id,
                    Ad = s.Ad,
                    Adres = s.Adres,
                    Kod = s.Kod,
                    Puan = "0",
                    Durum = s.Durum,
                    IsSelect = true,
                    MerkezIl = s.MerkezIl,
                    GuncellemeTarih = s.GuncellemeTarih == null ? s.EklemeTarih : s.GuncellemeTarih,
                    Kategoris = s.TedarikciKategoris.Select(tk => new KategoriByTedarikciListVM
                    {
                        Id = tk.KategoriId,
                        Ad = tk.Kategori.Ad
                    }).ToList(),
                    SirketCount = s.SirketTedarikcis.Count
                })
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }

        public async Task<bool> UpdateAsync(Tedarikci model, CancellationToken cancellationToken)
        {
            int count = 0;
            bool result = await _tedarikciWriteRepository.UpdateAsync(model);
            if (result)
                count = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return count != 0 ? true : false;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var data = await _tedarikciWriteRepository.Query
                .AsTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (data == null)
                throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");
            data.Durum = Domain.Enums.CommonStatus.Deactive;
            int count = await _unitOfWork.SaveChangesAsync();
            return count == 0 ? false : true;
        }

        public async Task<List<SirketBriefVM>> GetAssociatedSirketsAsync(long tedarikciId, CancellationToken cancellationToken)
        {
            return await _tedarikciReadRepository.Query
                .AsNoTracking()
                .Where(t => t.Id == tedarikciId)
                .SelectMany(t => t.SirketTedarikcis)
                .Select(st => new SirketBriefVM
                {
                    SirketId = st.SirketId,
                    SirketAd = st.Sirket.Ad,
                    IsPrimary = st.IsPrimary
                })
                .ToListAsync(cancellationToken);
        }
    }
}