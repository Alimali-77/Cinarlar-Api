using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ilces;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Ilces;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class IlceService : IIlceService
    {
        private readonly IIlceReadRepository _ilceReadRepository;
        private readonly IIlceWriteRepository _ilceWriteRepository;

        public IlceService(
            IIlceReadRepository ilceReadRepository,
            IIlceWriteRepository ilceWriteRepository)
        {
            _ilceReadRepository = ilceReadRepository;
            _ilceWriteRepository = ilceWriteRepository;
        }

        public async Task<(int totalCount, List<Ilce> datas)> GetFilterAsync(
            int page, int size, string query, long? sehirId, CancellationToken cancellationToken)
        {
            var filteredQuery = _ilceReadRepository.GetAll(false)
                .Where(i => i.Durum == CommonStatus.Active);

            if (sehirId.HasValue)
            {
                filteredQuery = filteredQuery.Where(i => i.SehirId == sehirId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                query = query.ToLower();
                filteredQuery = filteredQuery.Where(i =>
                    i.IlceName.ToLower().Contains(query));
            }

            var totalCount = await filteredQuery.CountAsync(cancellationToken);
            var datas = await filteredQuery
                .Include(i => i.Sehir)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return (totalCount, datas);
        }

        public async Task<Ilce> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            var ilce = await _ilceReadRepository.GetWhere(i => i.Id == id && i.Durum == CommonStatus.Active)
                .Include(i => i.Sehir)
                .FirstOrDefaultAsync(cancellationToken);

            return ilce;
        }

        public async Task<(bool result, long id)> CreateAsync(Ilce model, CancellationToken cancellationToken)
        {
            model.Durum = CommonStatus.Active;
            model.EklemeTarih = DateTime.Now;

            (bool result, Ilce entity) = await _ilceWriteRepository.InsertAsync(model, cancellationToken);

            if (result)
            {
                await _ilceWriteRepository.SaveAsync();
                return (true, entity.Id);
            }

            return (false, 0);
        }

        public async Task<bool> UpdateAsync(Ilce model, CancellationToken cancellationToken)
        {
            var existingIlce = await _ilceReadRepository.GetWhere(i => i.Id == model.Id && i.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingIlce == null)
                return false;

            existingIlce.IlceName = model.IlceName;
            existingIlce.SehirId = model.SehirId;
            existingIlce.GuncellemeTarih = DateTime.Now;

            bool result = await _ilceWriteRepository.UpdateAsync(existingIlce);

            if (result)
                await _ilceWriteRepository.SaveAsync();

            return result;
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var ilce = await _ilceReadRepository.GetWhere(i => i.Id == id && i.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (ilce == null)
                return false;

            ilce.Durum = CommonStatus.Deactive;
            ilce.GuncellemeTarih = DateTime.Now;

            bool result = await _ilceWriteRepository.UpdateAsync(ilce);

            if (result)
                await _ilceWriteRepository.SaveAsync();

            return result;
        }

        public async Task<List<IlceDropdownVM>> GetIlcesBySehirIdAsync(long sehirId, CancellationToken cancellationToken)
        {
            var ilces = await _ilceReadRepository
                .GetWhere(i => i.SehirId == sehirId && i.Durum == CommonStatus.Active)
                .Select(i => new IlceDropdownVM
                {
                    Id = i.Id,
                    IlceName = i.IlceName,
                    SehirId = i.SehirId
                })
                .OrderBy(i => i.IlceName)
                .ToListAsync(cancellationToken);

            return ilces;
        }

        public async Task<List<IlceDropdownVM>> GetIlcesDropdownAsync(CancellationToken cancellationToken)
        {
            var ilces = await _ilceReadRepository
                .GetWhere(i => i.Durum == CommonStatus.Active)
                .Select(i => new IlceDropdownVM
                {
                    Id = i.Id,
                    IlceName = i.IlceName,
                    SehirId = i.SehirId
                })
                .OrderBy(i => i.IlceName)
                .ToListAsync(cancellationToken);

            return ilces;
        }
    }
}