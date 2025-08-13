using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Malzemes;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Linq;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class MalzemeService : IMalzemeService
    {
        private readonly IMalzemeWriteRepository _malzemeWriteRepository;
        private readonly IMalzemeReadRepository _malzemeReadRepository;
        private readonly IUnitOfWork _unitOfWork;
        public MalzemeService(IMalzemeWriteRepository malzemeWriteRepository, IMalzemeReadRepository malzemeReadRepository, IUnitOfWork unitOfWork)
        {
            _malzemeReadRepository = malzemeReadRepository;
            _malzemeWriteRepository = malzemeWriteRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<(Malzeme malzeme, long ustKategoriId)> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            Malzeme? malzeme = await _malzemeReadRepository.Query
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Include(i => i.Kategori)
                .ThenInclude(i => i.Kategori1)
                .Include(i => i.Sirket) // Include Sirket navigation
                .FirstOrDefaultAsync(cancellationToken);

            return (malzeme, (malzeme.Kategori.Kategori1 == null ? 0 : malzeme.Kategori.Kategori1.Id));
        }

        public async Task<(int totalCount, List<Malzeme> datas)> GetFilterByKategoriAsync(int page, int size, long kategoriId, long? sirketId = null, bool? hasSirket = null, CancellationToken cancellationToken = default)
        {
            IQueryable<Malzeme> filterQuery = _malzemeReadRepository.Query.AsNoTracking();
            filterQuery = filterQuery.Include(i => i.Kategori);
            filterQuery = filterQuery.Include(i => i.Sirket);
            filterQuery = filterQuery.OrderByDescending(o => o.EklemeTarih);
            filterQuery = filterQuery.Where(x => x.KategoriId == kategoriId);

            // Apply SirketId filter if provided
            if (sirketId.HasValue)
            {
                filterQuery = filterQuery.Where(x => x.SirketId == sirketId.Value);
            }

            // Apply HasSirket filter if provided
            if (hasSirket.HasValue)
            {
                filterQuery = hasSirket.Value
                    ? filterQuery.Where(x => x.SirketId != null)
                    : filterQuery.Where(x => x.SirketId == null);
            }

            int totalCount = await filterQuery.CountAsync(cancellationToken);
            List<Malzeme> datas = await filterQuery
                .Skip(page * size)
                .Take(size)
                .Include(i => i.Kategori)
                .Include(i => i.Sirket)
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }

        public async Task<(int totalCount, List<Malzeme> datas)> GetFilterAsync(int page, int size, string? query, bool isFavori, bool isHizmet, long? sirketId = null, bool? hasSirket = null, CancellationToken cancellationToken = default)
        {
            IQueryable<Malzeme> filterQuery = _malzemeReadRepository.Query.AsNoTracking();

            filterQuery = filterQuery.Include(i => i.Kategori);
            filterQuery = filterQuery.Include(i => i.Sirket);

            filterQuery = filterQuery.OrderByDescending(o => o.EklemeTarih);
            if (isFavori)
                filterQuery = filterQuery.Where(x => x.IsFavori == true);

            if (!query.IsNullOrEmpty())
            {
                filterQuery = filterQuery.Where(x => x.Ad.ToLower().Contains(query) ||
                  x.Kategori.Ad.ToLower().Contains(query) ||
                  x.MalzemeAndKategoriText.ToLower().Contains(query) ||
                  (x.Sirket != null && x.Sirket.Ad.ToLower().Contains(query)) // Add search by company name
                );
            }

            if (isHizmet)
                filterQuery = filterQuery.Where(x => x.KategoriId == 15 || x.Kategori.UstKategoriId == 15); // HZM
            else
                filterQuery = filterQuery.Where(x => x.KategoriId != 15); // TLP

            // Apply SirketId filter if provided
            if (sirketId.HasValue)
            {
                filterQuery = filterQuery.Where(x => x.SirketId == sirketId.Value);
            }

            // Apply HasSirket filter if provided
            if (hasSirket.HasValue)
            {
                filterQuery = hasSirket.Value
                    ? filterQuery.Where(x => x.SirketId != null)
                    : filterQuery.Where(x => x.SirketId == null);
            }

            int totalCount = await filterQuery.CountAsync(cancellationToken);

            List<Malzeme> datas = await filterQuery
                .Skip(page * size)
                .Take(size)
                .Include(i => i.Kategori)
                .Include(i => i.Sirket)
                .ToListAsync(cancellationToken);

            return (totalCount, datas);
        }

        // New method to filter by SirketId
        public async Task<(int totalCount, List<Malzeme> datas)> GetFilterBySirketAsync(int page, int size, long sirketId, CancellationToken cancellationToken = default)
        {
            IQueryable<Malzeme> filterQuery = _malzemeReadRepository.Query.AsNoTracking();
            filterQuery = filterQuery.Include(i => i.Kategori);
            filterQuery = filterQuery.Include(i => i.Sirket);
            filterQuery = filterQuery.OrderByDescending(o => o.EklemeTarih);
            filterQuery = filterQuery.Where(x => x.SirketId == sirketId);

            int totalCount = await filterQuery.CountAsync(cancellationToken);
            List<Malzeme> datas = await filterQuery
                .Skip(page * size)
                .Take(size)
                .Include(i => i.Kategori)
                .Include(i => i.Sirket)
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }

        public async Task<(bool result, long id)> CreateAsync(Malzeme model, CancellationToken cancellationToken)
        {
            var _kodControl = await _malzemeReadRepository.Query.AsNoTracking().AnyAsync(x => x.Kod == model.Kod, cancellationToken);
            if (_kodControl)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Bu koda ait malzeme bulunmaktadır.");
            var result = await _malzemeWriteRepository.InsertAsync(model, cancellationToken);
            if (result.result)
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            return (result.result, result.entity.Id);
        }

        public async Task<bool> UpdateAsync(Malzeme model, CancellationToken cancellationToken)
        {
            bool result = await _malzemeWriteRepository.UpdateAsync(model);
            if (result)
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }
    }
}