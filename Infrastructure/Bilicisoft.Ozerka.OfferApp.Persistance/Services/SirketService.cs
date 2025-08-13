
// File: Bilicisoft.Ozerka.OfferApp.Persistance/Services/SirketService.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class SirketService : ISirketService
    {
        private readonly ISirketReadRepository _sirketReadRepository;
        private readonly ISirketWriteRepository _sirketWriteRepository;
        private readonly ISirketTedarikciService _sirketTedarikciService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public SirketService(
            ISirketReadRepository sirketReadRepository,
            ISirketWriteRepository sirketWriteRepository,
            ISirketTedarikciService sirketTedarikciService,
            IUnitOfWork unitOfWork,
            IWebHostEnvironment env)
        {
            _sirketReadRepository = sirketReadRepository;
            _sirketWriteRepository = sirketWriteRepository;
            _sirketTedarikciService = sirketTedarikciService;
            _unitOfWork = unitOfWork;
            _env = env;
        }

        public async Task<List<SirketListDropdownVM>> GetSirketsByDropdownAsync(CancellationToken cancellationToken)
        {
            return await _sirketReadRepository.Query
                .AsNoTracking()
                .Select(s => new SirketListDropdownVM
                {
                    Id = s.Id,
                    Ad = s.Ad,
                    Adres = s.Adres,
                    VergiDaire = s.VergiDaire,
                    VergiNo = s.VergiNo
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<(long id, bool success)> CreateSirketAsync(Sirket entity, IFormFile? file, List<long>? tedarikciIds = null)
        {
            if (file != null && file.Length > 0)
            {
                var imagesFolder = Path.Combine(_env.WebRootPath, "Images");
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);
                var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(imagesFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                entity.LogoUrl = $"Images/{fileName}";
            }

            entity.Durum = CommonStatus.Active;
            entity.EklemeTarih = DateTime.Now;
            await _sirketWriteRepository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            // Create tedarikci associations if provided
            if (tedarikciIds != null && tedarikciIds.Any())
            {
                await _sirketTedarikciService.CreateBulkAsync(entity.Id, true, tedarikciIds, CancellationToken.None);
            }

            return (entity.Id, true);
        }

        public async Task<bool> UpdateSirketAsync(Sirket entity, IFormFile? file)
        {
            if (file != null && file.Length > 0)
            {
                var imagesFolder = Path.Combine(_env.WebRootPath, "Images");
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);
                var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(imagesFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                entity.LogoUrl = $"Images/{fileName}";
            }

            entity.GuncellemeTarih = DateTime.Now;
            var result = await _sirketWriteRepository.UpdateAsync(entity);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteSirketAsync(long id)
        {
            // Ex: only delete if Active or Deactive, ignoring Passive
            var sirket = await _sirketReadRepository.Query
                .FirstOrDefaultAsync(x => x.Id == id &&
                    (x.Durum == CommonStatus.Active || x.Durum == CommonStatus.Deactive));
            if (sirket == null)
                return false;
            sirket.Durum = CommonStatus.Passive;
            sirket.GuncellemeTarih = DateTime.Now;
            var result = await _sirketWriteRepository.UpdateAsync(sirket);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<Sirket?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            return await _sirketReadRepository.Query
                .AsNoTracking()
                .Include(s => s.SirketTedarikcis)
                .ThenInclude(st => st.Tedarikci)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<(List<Sirket> data, int totalCount)> GetAllSirketsAsync(
            string? keyword, int page, int size, long? tedarikciId, CancellationToken cancellationToken)
        {
            var query = _sirketReadRepository.Query.AsNoTracking()
                .Where(s => s.Durum != CommonStatus.Passive);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(s =>
                       s.Ad.Contains(keyword)
                    || s.Email.Contains(keyword)
                    || s.VergiNo.Contains(keyword)
                    || s.Kod.Contains(keyword));
            }

            // Filter by TedarikciId if provided
            if (tedarikciId.HasValue)
            {
                query = query.Include(s => s.SirketTedarikcis)
                    .Where(s => s.SirketTedarikcis.Any(st => st.TedarikciId == tedarikciId.Value));
            }

            int totalCount = await query.CountAsync(cancellationToken);

            // Fix negative offset
            int skipCount = 0;
            if (page > 0)
                skipCount = page * size;

            List<Sirket> data = await query
                .OrderBy(s => s.Id)
                .Skip(skipCount)
                .Take(size)
                .Include(s => s.SirketTedarikcis)
                .ToListAsync(cancellationToken);

            return (data, totalCount);
        }

        public async Task<List<TedarikciBriefVM>> GetAssociatedTedarikcisAsync(long sirketId, CancellationToken cancellationToken)
        {
            return await _sirketReadRepository.Query
                .AsNoTracking()
                .Where(s => s.Id == sirketId)
                .SelectMany(s => s.SirketTedarikcis)
                .Select(st => new TedarikciBriefVM
                {
                    TedarikciId = st.TedarikciId,
                    TedarikciAd = st.Tedarikci.Ad,
                    IsPrimary = st.IsPrimary
                })
                .ToListAsync(cancellationToken);
        }
    }
}