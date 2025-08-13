using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class KategoriService : IKategoriService
    {
        private readonly IKategoriReadRepository _kategoriReadRepository;
        private readonly IKategoriWriteRepository _kategoriWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public KategoriService(
            IKategoriReadRepository kategoriReadRepository,
            IKategoriWriteRepository kategoriWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _kategoriReadRepository = kategoriReadRepository;
            _kategoriWriteRepository = kategoriWriteRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<KategoriDropdownModel>> GetKategorisDropdownAsync(long ustKategoriId)
        {
            List<KategoriDropdownModel> datas = await _kategoriReadRepository.Query
                .AsNoTracking()
                .Where(x => x.UstKategoriId == ustKategoriId)
                .Include(i => i.Kategoris)
                .Select(s => new KategoriDropdownModel
                {
                    Id = s.Id,
                    Ad = s.Ad,
                    Kategoris = s.Kategoris != null && s.Kategoris.Count != 0 ? s.Kategoris.Select(ss => new KategoriDropdownModel
                    {
                        Id = ss.Id,
                        Ad = ss.Ad,
                        Kategoris = new List<KategoriDropdownModel>()
                    }).ToList() : new List<KategoriDropdownModel>()
                })
                .ToListAsync();
            return datas;
        }

        public async Task<Kategori> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            Kategori? kategori = await _kategoriReadRepository.Query.AsNoTracking()
                .Where(x => x.Id == id)
                .Include(i => i.Kategori1)
                .FirstOrDefaultAsync(cancellationToken);
            return kategori;
        }

        public async Task<(int totalCount, List<Kategori> kategoris)> GetsAsync(int page, int size, CancellationToken cancellationToken)
        {
            IQueryable<Kategori> query = _kategoriReadRepository.Query.AsNoTracking();
            int totalCount = await query.CountAsync();
            List<Kategori> datas = await query
                .OrderBy(o => o.Ad)
                .Skip(page * size)
                .Take(size)
                .Include(i => i.Kategori1)
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }

        public async Task<List<Kategori>> GetKategorisAsync(long ustKategoriId, bool isAll, CancellationToken cancellationToken)
        {
            IQueryable<Kategori> query = _kategoriReadRepository.Query.AsNoTracking();

            if (ustKategoriId != 0)
                query = query.Where(x => x.UstKategoriId == ustKategoriId);
            else
            {
                if (isAll)
                    query = query;
                else
                    query = query.Where(x => x.IsUstKategori == true); // && x.Id != 15
            }

            List<Kategori> datas = await query
                .OrderBy(o => o.Ad)
                .ToListAsync(cancellationToken);
            return datas;
        }

        public async Task<(bool result, long id)> CreateAsync(Kategori model, CancellationToken cancellationToken)
        {
            var _kategoriCount = await _kategoriReadRepository.Query.CountAsync(c => c.Ad.ToLower() == model.Ad.ToLower());
            if (_kategoriCount > 0)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Aynı isimli kategori mevcuttur.");
            var result = await _kategoriWriteRepository.InsertAsync(model, cancellationToken);
            if (result.result)
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            return (result.result, result.entity.Id);
        }

        public async Task<bool> UpdateAsync(Kategori model, CancellationToken cancellationToken)
        {
            var _kategoriCount = await _kategoriReadRepository.Query.CountAsync(c => c.Ad.ToLower() == model.Ad.ToLower());
            if (_kategoriCount > 1)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Aynı isimli kategori mevcuttur.");
            bool result = await _kategoriWriteRepository.UpdateAsync(model);
            if (result)
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var data = await _kategoriWriteRepository.Query.AsTracking().Where(x => x.Id == id).FirstOrDefaultAsync();
            if (data.IsUstKategori)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Üst kategori silinemez.");
            data.Durum = Domain.Enums.CommonStatus.Deactive;
            int count = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return count == 0 ? false : true;
        }
    }
}
