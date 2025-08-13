using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ils;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Ils;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class IlService : IIlService
    {
        private readonly IIlReadRepository _ilReadRepository;
        private readonly IIlWriteRepository _ilWriteRepository;

        public IlService(
            IIlReadRepository ilReadRepository,
            IIlWriteRepository ilWriteRepository)
        {
            _ilReadRepository = ilReadRepository;
            _ilWriteRepository = ilWriteRepository;
        }

        public async Task<(int totalCount, List<Il> datas)> GetFilterAsync(
            int page, int size, string query, CancellationToken cancellationToken)
        {
            var filteredQuery = _ilReadRepository.GetAll(false)
                .Where(i => i.Durum == CommonStatus.Active);

            if (!string.IsNullOrWhiteSpace(query))
            {
                query = query.ToLower();
                filteredQuery = filteredQuery.Where(i =>
                    i.SehirName.ToLower().Contains(query));
            }

            var totalCount = await filteredQuery.CountAsync(cancellationToken);
            var datas = await filteredQuery
                .Include(i => i.Ilces.Where(ilce => ilce.Durum == CommonStatus.Active))
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return (totalCount, datas);
        }

        public async Task<Il> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            var il = await _ilReadRepository.GetWhere(i => i.Id == id && i.Durum == CommonStatus.Active)
                .Include(i => i.Ilces.Where(ilce => ilce.Durum == CommonStatus.Active))
                .FirstOrDefaultAsync(cancellationToken);

            return il;
        }

        public async Task<(bool result, long id)> CreateAsync(Il model, CancellationToken cancellationToken)
        {
            model.Durum = CommonStatus.Active;
            model.EklemeTarih = DateTime.Now;

            (bool result, Il entity) = await _ilWriteRepository.InsertAsync(model, cancellationToken);

            if (result)
            {
                await _ilWriteRepository.SaveAsync();
                return (true, entity.Id);
            }

            return (false, 0);
        }

        public async Task<bool> UpdateAsync(Il model, CancellationToken cancellationToken)
        {
            var existingIl = await _ilReadRepository.GetWhere(i => i.Id == model.Id && i.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingIl == null)
                return false;

            existingIl.SehirName = model.SehirName;
            existingIl.GuncellemeTarih = DateTime.Now;

            bool result = await _ilWriteRepository.UpdateAsync(existingIl);

            if (result)
                await _ilWriteRepository.SaveAsync();

            return result;
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var il = await _ilReadRepository.GetWhere(i => i.Id == id && i.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (il == null)
                return false;

            il.Durum = CommonStatus.Deactive;
            il.GuncellemeTarih = DateTime.Now;

            bool result = await _ilWriteRepository.UpdateAsync(il);

            if (result)
                await _ilWriteRepository.SaveAsync();

            return result;
        }

        public async Task<List<IlDropdownVM>> GetIlsDropdownAsync(CancellationToken cancellationToken)
        {
            var ils = await _ilReadRepository
                .GetWhere(i => i.Durum == CommonStatus.Active)
                .Select(i => new IlDropdownVM
                {
                    Id = i.Id,
                    SehirName = i.SehirName
                })
                .OrderBy(i => i.SehirName)
                .ToListAsync(cancellationToken);

            return ils;
        }
    }
}