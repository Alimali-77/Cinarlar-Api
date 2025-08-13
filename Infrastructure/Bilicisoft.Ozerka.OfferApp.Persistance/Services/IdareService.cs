using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Idares;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Idares;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class IdareService : IIdareService
    {
        private readonly IIdareReadRepository _idaresReadRepository;
        private readonly IIdareWriteRepository _idaresWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public IdareService(
            IIdareReadRepository idaresReadRepository,
            IIdareWriteRepository idaresWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _idaresReadRepository = idaresReadRepository;
            _idaresWriteRepository = idaresWriteRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Idare> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            var data = await _idaresReadRepository.Query.AsNoTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
            return data;
        }

        public async Task<(int totalCount, List<Idare> datas)> GetFilterAsync(int page, int size, string? query, CancellationToken cancellationToken)
        {
            IQueryable<Idare> filterQuery = _idaresReadRepository.Query.AsNoTracking();
            int totalCount = await filterQuery.CountAsync();
            var datas = await filterQuery
                .OrderByDescending(o => o.EklemeTarih)
                .Skip(page * size)
                .Take(size)
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }

        public async Task<(bool result, long id)> CreateAsync(Idare model, CancellationToken cancellationToken)
        {
            (bool result, Idare entity) result = new();
            try
            {
                result = await _idaresWriteRepository.InsertAsync(model, cancellationToken);
                if (result.result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                result.result = false;
                result.entity = new Idare() { Id = 0 };
                throw;
            }
            return (result.result, result.entity.Id);
        }

        public async Task<bool> UpdateAsync(Idare model, CancellationToken cancellationToken)
        {
            bool result;
            try
            {
                result = await _idaresWriteRepository.UpdateAsync(model);
                if (result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                result = false;
                throw;
            }
            return result;
        }

        public async Task<List<IdareListVM>> GetsIdareDropdownAsync(CancellationToken cancellationToken)
        {
            List<IdareListVM> datas = await _idaresReadRepository.Query
                .AsNoTracking()
                .Select(s => new IdareListVM
                {
                    Id = s.Id,
                    Ad = s.Ad
                })
                .ToListAsync(cancellationToken);
            return datas;
        }
    }
}
