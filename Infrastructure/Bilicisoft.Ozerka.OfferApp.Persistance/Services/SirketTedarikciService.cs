// File: Bilicisoft.Ozerka.OfferApp.Persistance/Services/SirketTedarikciService.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.SirketTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SirketTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class SirketTedarikciService : ISirketTedarikciService
    {
        private readonly ISirketTedarikciReadRepository _sirketTedarikciReadRepository;
        private readonly ISirketTedarikciWriteRepository _sirketTedarikciWriteRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SirketTedarikciService(
            ISirketTedarikciReadRepository sirketTedarikciReadRepository,
            ISirketTedarikciWriteRepository sirketTedarikciWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _sirketTedarikciReadRepository = sirketTedarikciReadRepository;
            _sirketTedarikciWriteRepository = sirketTedarikciWriteRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool result, long id)> CreateAsync(SirketTedarikci model, CancellationToken cancellationToken)
        {
            // Check if relationship already exists
            bool exists = await _sirketTedarikciReadRepository.Query
                .AnyAsync(x => x.SirketId == model.SirketId && x.TedarikciId == model.TedarikciId, cancellationToken);

            if (exists)
            {
                throw new BaseException(StatusCodes.Status400BadRequest,
                    "Bu şirket ve tedarikçi arasında ilişki zaten mevcut.");
            }

            model.EklemeTarih = DateTime.Now;
            model.Durum = CommonStatus.Active;

            var result = await _sirketTedarikciWriteRepository.InsertAsync(model, cancellationToken);
            if (result.result)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return (result.result, result.entity.Id);
        }

        public async Task<bool> UpdateAsync(SirketTedarikci model, CancellationToken cancellationToken)
        {
            model.GuncellemeTarih = DateTime.Now;
            bool result = await _sirketTedarikciWriteRepository.UpdateAsync(model);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var entity = await _sirketTedarikciReadRepository.Query
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (entity == null)
            {
                throw new BaseException(StatusCodes.Status404NotFound, "İlişki bulunamadı.");
            }

            bool result = await _sirketTedarikciWriteRepository.RemoveAsync(id);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }

        public async Task<SirketTedarikci?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            return await _sirketTedarikciReadRepository.Query
                .AsNoTracking()
                .Include(st => st.Sirket)
                .Include(st => st.Tedarikci)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<List<SirketTedarikciListVM>> GetBySirketIdAsync(long sirketId, CancellationToken cancellationToken)
        {
            return await _sirketTedarikciReadRepository.Query
                .AsNoTracking()
                .Where(x => x.SirketId == sirketId)
                .Include(st => st.Tedarikci)
                .Include(st => st.Sirket)
                .Select(st => new SirketTedarikciListVM
                {
                    Id = st.Id,
                    SirketId = st.SirketId,
                    SirketAd = st.Sirket.Ad,
                    TedarikciId = st.TedarikciId,
                    TedarikciAd = st.Tedarikci.Ad,
                    Notes = st.Notes,
                    IsPrimary = st.IsPrimary,
                    EklemeTarih = st.EklemeTarih,
                    GuncellemeTarih = st.GuncellemeTarih,
                    Durum = st.Durum
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<SirketTedarikciListVM>> GetByTedarikciIdAsync(long tedarikciId, CancellationToken cancellationToken)
        {
            return await _sirketTedarikciReadRepository.Query
                .AsNoTracking()
                .Where(x => x.TedarikciId == tedarikciId)
                .Include(st => st.Sirket)
                .Include(st => st.Tedarikci)
                .Select(st => new SirketTedarikciListVM
                {
                    Id = st.Id,
                    SirketId = st.SirketId,
                    SirketAd = st.Sirket.Ad,
                    TedarikciId = st.TedarikciId,
                    TedarikciAd = st.Tedarikci.Ad,
                    Notes = st.Notes,
                    IsPrimary = st.IsPrimary,
                    EklemeTarih = st.EklemeTarih,
                    GuncellemeTarih = st.GuncellemeTarih,
                    Durum = st.Durum
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<(int totalCount, List<SirketTedarikciListVM> datas)> GetFilterAsync(
            int page, int size, long? sirketId, long? tedarikciId, CancellationToken cancellationToken)
        {
            IQueryable<SirketTedarikci> query = _sirketTedarikciReadRepository.Query.AsNoTracking();

            if (sirketId.HasValue)
            {
                query = query.Where(x => x.SirketId == sirketId.Value);
            }

            if (tedarikciId.HasValue)
            {
                query = query.Where(x => x.TedarikciId == tedarikciId.Value);
            }

            int totalCount = await query.CountAsync(cancellationToken);

            var data = await query
                .Skip(page * size)
                .Take(size)
                .Include(st => st.Sirket)
                .Include(st => st.Tedarikci)
                .OrderByDescending(x => x.EklemeTarih)
                .Select(st => new SirketTedarikciListVM
                {
                    Id = st.Id,
                    SirketId = st.SirketId,
                    SirketAd = st.Sirket.Ad,
                    TedarikciId = st.TedarikciId,
                    TedarikciAd = st.Tedarikci.Ad,
                    Notes = st.Notes,
                    IsPrimary = st.IsPrimary,
                    EklemeTarih = st.EklemeTarih,
                    GuncellemeTarih = st.GuncellemeTarih,
                    Durum = st.Durum
                })
                .ToListAsync(cancellationToken);

            return (totalCount, data);
        }

        public async Task<bool> CreateBulkAsync(long entityId, bool isSirket, List<long> relatedIds, CancellationToken cancellationToken)
        {
            var now = DateTime.Now;
            var newEntities = new List<SirketTedarikci>();

            // Get existing relationships to avoid duplicates
            var query = _sirketTedarikciReadRepository.Query.AsNoTracking();
            List<SirketTedarikci> existingRelationships;

            if (isSirket)
            {
                // entityId is SirketId
                existingRelationships = await query.Where(x => x.SirketId == entityId).ToListAsync(cancellationToken);

                foreach (var tedarikciId in relatedIds)
                {
                    if (!existingRelationships.Any(x => x.TedarikciId == tedarikciId))
                    {
                        newEntities.Add(new SirketTedarikci
                        {
                            SirketId = entityId,
                            TedarikciId = tedarikciId,
                            EklemeTarih = now,
                            Durum = CommonStatus.Active
                        });
                    }
                }
            }
            else
            {
                // entityId is TedarikciId
                existingRelationships = await query.Where(x => x.TedarikciId == entityId).ToListAsync(cancellationToken);

                foreach (var sirketId in relatedIds)
                {
                    if (!existingRelationships.Any(x => x.SirketId == sirketId))
                    {
                        newEntities.Add(new SirketTedarikci
                        {
                            SirketId = sirketId,
                            TedarikciId = entityId,
                            EklemeTarih = now,
                            Durum = CommonStatus.Active
                        });
                    }
                }
            }

            if (newEntities.Any())
            {
                await _sirketTedarikciWriteRepository.AddRangeAsync(newEntities, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return true;
            }

            return false;
        }

        public async Task<bool> UpdateBulkAsync(long entityId, bool isSirket, List<long> relatedIds, CancellationToken cancellationToken)
        {
            // First get all existing relationships
            IQueryable<SirketTedarikci> query = _sirketTedarikciReadRepository.Query.AsNoTracking();
            List<SirketTedarikci> existingRelationships;

            if (isSirket)
            {
                // entityId is SirketId
                existingRelationships = await query.Where(x => x.SirketId == entityId).ToListAsync(cancellationToken);

                // Delete relationships that are not in the new list
                var toDelete = existingRelationships
                    .Where(x => !relatedIds.Contains(x.TedarikciId))
                    .ToList();

                if (toDelete.Any())
                {
                    _sirketTedarikciWriteRepository.RemoveRange(toDelete);
                }

                // Add new relationships
                var existingTedarikciIds = existingRelationships.Select(x => x.TedarikciId).ToList();
                var newTedarikciIds = relatedIds.Where(id => !existingTedarikciIds.Contains(id)).ToList();

                if (newTedarikciIds.Any())
                {
                    await CreateBulkAsync(entityId, true, newTedarikciIds, cancellationToken);
                }
            }
            else
            {
                // entityId is TedarikciId
                existingRelationships = await query.Where(x => x.TedarikciId == entityId).ToListAsync(cancellationToken);

                // Delete relationships that are not in the new list
                var toDelete = existingRelationships
                    .Where(x => !relatedIds.Contains(x.SirketId))
                    .ToList();

                if (toDelete.Any())
                {
                    _sirketTedarikciWriteRepository.RemoveRange(toDelete);
                }

                // Add new relationships
                var existingSirketIds = existingRelationships.Select(x => x.SirketId).ToList();
                var newSirketIds = relatedIds.Where(id => !existingSirketIds.Contains(id)).ToList();

                if (newSirketIds.Any())
                {
                    await CreateBulkAsync(entityId, false, newSirketIds, cancellationToken);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteBySirketAndTedarikciAsync(long sirketId, long tedarikciId, CancellationToken cancellationToken)
        {
            var relationship = await _sirketTedarikciReadRepository.Query
                .FirstOrDefaultAsync(x => x.SirketId == sirketId && x.TedarikciId == tedarikciId, cancellationToken);

            if (relationship == null)
            {
                return false;
            }

            bool result = _sirketTedarikciWriteRepository.Remove(relationship);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return true;
            }

            return false;
        }

        public async Task<bool> SetPrimaryRelationshipAsync(long id, CancellationToken cancellationToken)
        {
            var relationship = await _sirketTedarikciReadRepository.Query
                .Include(st => st.Sirket)
                .Include(st => st.Tedarikci)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (relationship == null)
            {
                throw new BaseException(StatusCodes.Status404NotFound, "İlişki bulunamadı.");
            }

            // First, unset any existing primary relationships for this Sirket with this Tedarikci
            var existingPrimaries = await _sirketTedarikciReadRepository.Query
                .Where(x =>
                    x.SirketId == relationship.SirketId &&
                    x.TedarikciId == relationship.TedarikciId &&
                    x.IsPrimary &&
                    x.Id != id)
                .ToListAsync(cancellationToken);

            foreach (var primary in existingPrimaries)
            {
                primary.IsPrimary = false;
                primary.GuncellemeTarih = DateTime.Now;
                await _sirketTedarikciWriteRepository.UpdateAsync(primary);
            }

            // Set this one as primary
            relationship.IsPrimary = true;
            relationship.GuncellemeTarih = DateTime.Now;
            bool result = await _sirketTedarikciWriteRepository.UpdateAsync(relationship);

            if (result || existingPrimaries.Any())
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return true;
            }

            return false;
        }
    }
}