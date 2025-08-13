using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemeDetays;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TalepMalzemeDetayService : ITalepMalzemeDetayService
    {
        private readonly ITalepMalzemeDetayReadRepository _talepMalzemeDetayReadRepository;
        private readonly ITalepMalzemeDetayWriteRepository _talepMalzemeDetayWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public (long id, string userName) _adminUser { get; set; }
        public TalepMalzemeDetayService(
            IClientUtility clientUtility,
            ITalepMalzemeDetayReadRepository talepMalzemeDetayReadRepository,
            ITalepMalzemeDetayWriteRepository talepMalzemeDetayWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _talepMalzemeDetayReadRepository = talepMalzemeDetayReadRepository;
            _talepMalzemeDetayWriteRepository = talepMalzemeDetayWriteRepository;
            _unitOfWork = unitOfWork;
            _adminUser = clientUtility.GetAdminUser();
        }

        // TalepTeklif ID ye göre malzemeleri kontrol et - boolean sonuç dön !
        public async Task<bool> SiparisMalzemeControlByTalepTeklifIdAsync(long talepTeklifId)
        {
            bool result = true;
            try
            {
                var talepMalzemes = await _talepMalzemeDetayReadRepository.Query.AsNoTracking().Where(x => x.TalepTeklifId == talepTeklifId).ToListAsync();
                result = talepMalzemes.Any(a =>
                a.EnumTalepMalzemeDetayDurum == Domain.Enums.EnumTalepMalzemeDetayDurum.Eksik ||
                a.EnumTalepMalzemeDetayDurum == Domain.Enums.EnumTalepMalzemeDetayDurum.Degerlendiriliyor);
            }
            catch (Exception e)
            {
                result = false;
                throw;
            }
            return result;
        }

        // Şantiye / Depo / Yetkili - Malzeme Onay ( stok kontrol )
        public async Task<bool> UpdateAsync(long id, double gelenMiktar, long siparisId, CancellationToken cancellationToken)
        {
            gelenMiktar = Math.Round(gelenMiktar, 2); // ToDo
            bool result = true;
            var talepMalzemeDetay = await _talepMalzemeDetayWriteRepository.Query.AsTracking().Where(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
            if (talepMalzemeDetay == null)
                throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");
            talepMalzemeDetay.Miktar = Math.Round(talepMalzemeDetay.Miktar, 2);
            if (talepMalzemeDetay.Miktar < gelenMiktar)
            {
                result = false;
                throw new BaseException(StatusCodes.Status500InternalServerError, "Gelen miktar, teklifte belirtilen miktardan büyük olamaz.");
            }
            try
            {
                talepMalzemeDetay.TalepMalzemeDetayKontrols = new List<TalepMalzemeDetayKontrol>();
                talepMalzemeDetay.TalepMalzemeDetayKontrols.Add(new()
                {
                    SiparisId = siparisId,
                    MevcutDeger = talepMalzemeDetay.GelenMiktar,
                    YeniDeger = gelenMiktar
                });

                if (talepMalzemeDetay.Miktar == gelenMiktar)
                    talepMalzemeDetay.EnumTalepMalzemeDetayDurum = Domain.Enums.EnumTalepMalzemeDetayDurum.Tamamlandi;
                else
                    talepMalzemeDetay.EnumTalepMalzemeDetayDurum = Domain.Enums.EnumTalepMalzemeDetayDurum.Eksik;
                talepMalzemeDetay.GelenMiktar = gelenMiktar;

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception)
            {
                result = false;
                throw;
            }
            return result;
        }

        // list update !
        public async Task<bool> UpdateRangeAsync(List<long> oldIds, List<long> ids, CancellationToken cancellationToken)
        {
            bool result = true;
            try
            {
                var datas = await _talepMalzemeDetayReadRepository.Query.AsTracking()
               .Where(x => ids.Any(a => a == x.Id))
               .ToListAsync(cancellationToken);

                //List<long> notIds = ids.Except(oldIds).ToList();

                List<long> notIds = oldIds.Except(ids).ToList();

                var notDatas = await _talepMalzemeDetayReadRepository.Query.AsTracking()
                    .Where(x => notIds.Any(a => a == x.Id))
                    .ToListAsync(cancellationToken);

                //var talepMalzemes = await _talepMalzemeDetayReadRepository.Query.AsTracking()
                //    .Where(x => x.UstTalepId == talepId)
                //    .ToListAsync(cancellationToken);

                foreach (var item in notDatas)
                {
                    item.IsSelect = false;
                    item.GuncelleyenId = _adminUser.id;
                }

                foreach (var item in datas)
                {
                    item.IsSelect = true;
                    item.GuncelleyenId = _adminUser.id;
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
                result = true;
            }
            catch (Exception)
            {
                result = false;
                throw;
            }

            return result;
        }

    }
}
