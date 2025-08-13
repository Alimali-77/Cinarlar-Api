using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TalepDokumanService : ITalepDokumanService
    {
        private readonly ITalepDokumanReadRepository _talepDokumanReadRepository;
        private readonly ITalepDokumanWriteRepository _talepDokumanWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> _userManager;
        public (long id, string userName) _adminUser { get; set; }
        public TalepDokumanService(
            IClientUtility clientUtility,
            UserManager<User> userManager,
            ITalepDokumanReadRepository talepDokumanReadRepository,
            ITalepDokumanWriteRepository talepDokumanWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _adminUser = clientUtility.GetAdminUser();
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _talepDokumanWriteRepository = talepDokumanWriteRepository;
            _talepDokumanReadRepository = talepDokumanReadRepository;
        }

        public async Task<(bool result, long id)> CreateAsync(TalepDokuman model, CancellationToken cancellationToken)
        {
            model.EkleyenId = _adminUser.id;
            (bool result, TalepDokuman entity) result = new();
            try
            {
                result = await _talepDokumanWriteRepository.InsertAsync(model, cancellationToken);
                if (result.result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                result.result = false;
                result.entity = new TalepDokuman() { Id = 0 };
                throw;
            }
            return (result.result, result.entity.Id);
        }

        public async Task<List<TalepDokumanByTalepListDTO>> GetTalepDokumansByTalepIdAsync(long talepId, long? ustTalepId, CancellationToken cancellationToken)
        {
            var userQuery = _userManager.Users.AsNoTracking();
            var filterQuery = _talepDokumanReadRepository.Query.AsNoTracking();
            if (ustTalepId != null && ustTalepId != 0)
                filterQuery = filterQuery.Where(x => x.TalepId == ustTalepId || x.TalepId == talepId);
            else
                filterQuery = filterQuery.Where(x => x.TalepId == talepId);
            var datas = await filterQuery.Join(
                    userQuery,
                    tm => tm.EkleyenId,
                    u => u.Id,
                    (tm, u) => new TalepDokumanByTalepListDTO
                    {
                        Ad = tm.Ad,
                        Path = tm.Path,
                        Tarih = tm.EklemeTarih,
                        Yukleyen = u.AdSoyad,
                        YukleyenId = u.Id,
                        Id = tm.Id
                    }).ToListAsync();

            return datas;
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var data = await _talepDokumanWriteRepository.Query.AsTracking()
                .Where(x => x.Id == id)
                .Include(i => i.Dokuman)
                .Include(i => i.Talep)
                .ThenInclude(t => t.Taleps)
                .FirstOrDefaultAsync(cancellationToken);
            if (data == null)
                throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");
            int _control = data.Talep.Taleps.Count(x => x.EnumTalepDurum != Domain.Enums.EnumTalepDurum.Talep || x.EnumTalepDurum != Domain.Enums.EnumTalepDurum.Taslak);
            if (_control != 0)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Süreç başladığı için bu dokümanı silemezsiniz.");
            data.Durum = Domain.Enums.CommonStatus.Deactive;
            data.Dokuman.Durum = Domain.Enums.CommonStatus.Deactive;
            int count = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return count == 0 ? false : true;
        }
    }
}
