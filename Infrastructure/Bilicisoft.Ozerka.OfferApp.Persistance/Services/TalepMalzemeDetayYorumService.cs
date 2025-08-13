using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemeDetayYorums;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemeDetayYorums;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TalepMalzemeDetayYorumService : ITalepMalzemeDetayYorumService
    {
        private readonly ITalepMalzemeDetayYorumReadRepository _talepMalzemeDetayYorumReadRepository;
        private readonly ITalepMalzemeDetayYorumWriteRepository _talepMalzemeDetayYorumWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public (long id, string userName) _adminUser { get; set; }
        public TalepMalzemeDetayYorumService(
            ITalepMalzemeDetayYorumReadRepository talepMalzemeDetayYorumReadRepository,
            ITalepMalzemeDetayYorumWriteRepository talepMalzemeDetayYorumWriteRepository,
            IUnitOfWork unitOfWork,
            IClientUtility clientUtility)
        {
            _talepMalzemeDetayYorumReadRepository = talepMalzemeDetayYorumReadRepository;
            _talepMalzemeDetayYorumWriteRepository = talepMalzemeDetayYorumWriteRepository;
            _unitOfWork = unitOfWork;
            _adminUser = clientUtility.GetAdminUser();
        }

        public async Task<List<TalepMalzemeDetayYorumControlVM>> GetTalepMalzemeDetayYorumsByTalepId(long talepId, CancellationToken cancellationToken)
        {
            // List<TalepMalzemeDetayYorumControlVM> resultVMs = new List<TalepMalzemeDetayYorumControlVM>();
            var datas = await _talepMalzemeDetayYorumReadRepository.Query.AsNoTracking()
                .Where(x => x.TalepId == talepId && x.TalepMalzemeId != 0)
                .ToListAsync(cancellationToken);

            var resultVMs = datas.GroupBy(b => b.TalepMalzemeId)
                .Select(s => new TalepMalzemeDetayYorumControlVM
                {
                    TalepId = talepId,
                    TalepMalzemeId = s.Key,
                    Ad = "-",
                    Sayi = s.Count(),
                    Tarih = System.DateTime.Now,
                }).ToList();
            return resultVMs;
        }

        public async Task<List<TalepMalzemeDetayYorumListVM>> Gets(long id, long talepMalzemeId, CancellationToken cancellationToken)
        {
            var _dataQuery = _talepMalzemeDetayYorumReadRepository.Query.AsNoTracking();
            _dataQuery = _dataQuery.Where(x => x.TalepId == id);
            if (talepMalzemeId != -1)
                _dataQuery = _dataQuery.Where(x => x.TalepMalzemeId == talepMalzemeId);
            else
                _dataQuery = _dataQuery.Where(x => x.TalepMalzemeId == 0);
            var datas = await _dataQuery
                .OrderByDescending(o => o.EklemeTarih)
                .Select(s => new TalepMalzemeDetayYorumListVM
                {
                    Aciklama = s.Aciklama != null ? s.Aciklama : "-",
                    UserName = s.UserName != null ? s.UserName : "-",
                    Tarih = s.EklemeTarih
                })
                .ToListAsync(cancellationToken);
            return datas;
        }

        public async Task<(bool result, long id)> CreateAsync(TalepMalzemeDetayYorum model, CancellationToken cancellationToken)
        {
            (bool result, TalepMalzemeDetayYorum entity) result = new();
            try
            {
                model.TalepMalzemeId = model.TalepMalzemeId != -1 ? model.TalepMalzemeId : 0;
                model.EkleyenId = _adminUser.id;
                model.UserName = _adminUser.userName;
                result = await _talepMalzemeDetayYorumWriteRepository.InsertAsync(model, cancellationToken);
                if (result.result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                result.result = false;
                result.entity = new TalepMalzemeDetayYorum() { Id = 0 };
                throw;
            }
            return (result.result, result.entity.Id);
        }


    }
}
