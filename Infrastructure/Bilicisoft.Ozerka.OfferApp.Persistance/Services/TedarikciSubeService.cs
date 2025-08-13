using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciSubes;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TedarikciSubeService : ITedarikciSubeService
    {
        private readonly ITedarikciSubeReadRepository _tedarikciSubeReadRepository;
        private readonly ITedarikciSubeWriteRepository _tedarikciSubeWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public TedarikciSubeService(ITedarikciSubeWriteRepository tedarikciSubeWriteRepository, ITedarikciSubeReadRepository tedarikciSubeReadRepository, IUnitOfWork unitOfWork)
        {
            _tedarikciSubeReadRepository = tedarikciSubeReadRepository;
            _tedarikciSubeWriteRepository = tedarikciSubeWriteRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<(bool result, long id)> CreateAsync(TedarikciSube model, CancellationToken cancellationToken)
        {
            (bool result, TedarikciSube entity) data = new();
            try
            {
                if (model.Id != 0)
                {
                    bool _result = await _tedarikciSubeWriteRepository.UpdateAsync(model);
                    data.result = _result;
                    data.entity = model;
                }
                else
                {
                    data = await _tedarikciSubeWriteRepository.InsertAsync(model, cancellationToken);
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
            var data = await _tedarikciSubeWriteRepository.Query.AsTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
            if (data == null)
                throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");
            data.Durum = Domain.Enums.CommonStatus.Passive;
            int count = await _unitOfWork.SaveChangesAsync();
            return count == 0 ? false : true;
        }

        public async Task<(int totalCount, List<TedarikciSube> datas)> GetFilterAsync(int page, int size, long tedarikciId, string? query, CancellationToken cancellationToken)
        {
            IQueryable<TedarikciSube> _filterQuery = _tedarikciSubeReadRepository.Query.AsNoTracking();
            _filterQuery = _filterQuery.Where(x => x.TedarikciId == tedarikciId);
            int totalCount = await _filterQuery.CountAsync();
            var datas = await _filterQuery
                .Skip(page * size)
                .Take(size)
                .ToListAsync();
            return (totalCount, datas);
        }
    }
}
