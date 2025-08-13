using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepGiders;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TalepGiderService : ITalepGiderService
    {
        private readonly ITalepGiderReadRepository _talepGiderReadRepository;
        private readonly ITalepGiderWriteRepository _talepGiderWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public TalepGiderService(
            ITalepGiderReadRepository talepGiderReadRepository,
            ITalepGiderWriteRepository talepGiderWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _talepGiderReadRepository = talepGiderReadRepository;
            _talepGiderWriteRepository = talepGiderWriteRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TalepTeklifKarsilastirmaTalepGiderVM>> GetTalepGidersByTalepIdAsync(long talepId)
        {
            var datas = await _talepGiderReadRepository.Query.AsNoTracking()
                .Where(x => x.TalepId == talepId)
                .Select(s => new TalepTeklifKarsilastirmaTalepGiderVM
                {
                    Id = s.Id,
                    Ad = $"{s.EnumGider.ToString()} ({s.Aciklama})",
                    Tutar = s.Tutar,
                    EnumGider = s.EnumGider,
                    TalepTeklifId = s.TalepTeklifId,
                    TedarikciId = s.TedarikciId
                })
                .ToListAsync();
            return datas;
        }

        public async Task<(bool result, long id)> CreateOrUpdateAsync(TalepGider model, CancellationToken cancellationToken)
        {
            (bool result, long id) data = new(false, 0);
            try
            {
                if (model.Id != 0)
                {
                    // update
                    var _updatedResult = await _talepGiderWriteRepository.UpdateAsync(model);
                    data = new(_updatedResult, model.Id);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                else
                {
                    // create
                    var _createdResult = await _talepGiderWriteRepository.InsertAsync(model, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    data = new(_createdResult.result, _createdResult.entity.Id);
                }
            }
            catch (Exception e)
            {
                data = new(false, 0);
                throw;
            }
            return data;
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var data = await _talepGiderReadRepository.Query.AsNoTracking().Where(x => x.Id == id).FirstOrDefaultAsync();
            if (data == null)
                throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");
            var result = await _talepGiderWriteRepository.RemoveAsync(data.Id);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result;
        }

        public async Task<(int totalCount, List<TalepGider> datas)> GetFilterByTalepIdAsync(int page, int size, long talepId, CancellationToken cancellationToken)
        {
            IQueryable<TalepGider> _filterQuery = _talepGiderReadRepository.Query.AsNoTracking();
            _filterQuery = _filterQuery.Where(x =>
            x.TalepId == talepId &&
            x.TedarikciId == null && 
            x.TalepTeklifId == null);
            int totalCount = await _filterQuery.CountAsync();
            var datas = await _filterQuery
                .Skip(size * page)
                .Take(size)
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }
    }
}
