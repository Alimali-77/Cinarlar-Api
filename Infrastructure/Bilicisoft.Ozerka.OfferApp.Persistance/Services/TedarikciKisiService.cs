using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciKisis;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TedarikciKisiService : ITedarikciKisiService
    {
        private readonly ITedarikciKisiReadRepository _tedarikciKisiReadRepository;
        private readonly ITedarikciKisiWriteRepository _tedarikciKisiWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public TedarikciKisiService(ITedarikciKisiReadRepository tedarikciKisiReadRepository, ITedarikciKisiWriteRepository tedarikciKisiWriteRepository, IUnitOfWork unitOfWork)
        {
            _tedarikciKisiReadRepository = tedarikciKisiReadRepository;
            _tedarikciKisiWriteRepository = tedarikciKisiWriteRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool result, long id)> CreateAsync(TedarikciKisi model, CancellationToken cancellationToken)
        {
            (bool result, TedarikciKisi entity) data = new();
            try
            {
                if (model.Id != 0)
                {
                    bool _result = await _tedarikciKisiWriteRepository.UpdateAsync(model);
                    data.result = _result;
                    data.entity = model;
                }
                else
                {
                    data = await _tedarikciKisiWriteRepository.InsertAsync(model, cancellationToken);
                }

                if (data.result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception)
            {
                data.result = false;
                throw;
            }
            return (data.result, data.entity.Id);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var data = await _tedarikciKisiWriteRepository.Query.AsTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (data == null)
                throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");
            data.Durum = Domain.Enums.CommonStatus.Passive;
            int count = await _unitOfWork.SaveChangesAsync();
            return count == 0 ? false : true;
        }

        public async Task<(int totalCount, List<TedarikciKisi> datas)> GetFilterAsync(int page, int size, long tedarikciId, string? query, CancellationToken cancellationToken)
        {
            IQueryable<TedarikciKisi> _filterQuery = _tedarikciKisiReadRepository.Query.AsNoTracking();
            _filterQuery = _filterQuery.Where(x => x.TedarikciId == tedarikciId);
            int totalCount = await _filterQuery.CountAsync();
            var datas = await _filterQuery
                .Include(i => i.TedarikciSube)
                .Skip(page * size)
                .Take(size)
                .ToListAsync();
            return (totalCount, datas);
        }
    }
}
