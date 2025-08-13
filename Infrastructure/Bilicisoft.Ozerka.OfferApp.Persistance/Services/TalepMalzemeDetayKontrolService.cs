using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemeDetayKontrols;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemeDetayKontrols;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TalepMalzemeDetayKontrolService : ITalepMalzemeDetayKontrolService
    {
        private readonly ITalepMalzemeDetayKontrolReadRepository _talepMalzemeDetayKontrolReadRepository;
        public TalepMalzemeDetayKontrolService(ITalepMalzemeDetayKontrolReadRepository talepMalzemeDetayKontrolReadRepository)
        {
            _talepMalzemeDetayKontrolReadRepository = talepMalzemeDetayKontrolReadRepository;
        }

        public async Task<List<TalepMalzemeDetayStokKontrolListDTO>> GetTalepMalzemesBySiparisIdAsync(long siparisId)
        {
            var datas = await _talepMalzemeDetayKontrolReadRepository.Query.AsNoTracking()
                .Where(x => x.SiparisId == siparisId)
                .Include(i => i.TalepMalzemeDetay)
                .Select(s => new TalepMalzemeDetayStokKontrolListDTO
                {
                    Id = s.Id,
                    Ad = s.TalepMalzemeDetay.Ad,
                    EnumBirim = s.TalepMalzemeDetay.EnumBirim,
                    MalzemeId = s.TalepMalzemeDetay.TalepMalzeme.MalzemeId,
                    Miktar = s.YeniDeger - s.MevcutDeger
                })
                .ToListAsync();
            return datas;
        }

        public async Task<List<TalepMalzemeDetayKontrolListDTO>> GetsAsync(long siparisId, CancellationToken cancellationToken)
        {
            List<TalepMalzemeDetayKontrolListDTO> datas = new();
            try
            {
                datas = await _talepMalzemeDetayKontrolReadRepository.Query.AsNoTracking()
                .Where(x => x.SiparisId == siparisId)
                .Include(i => i.TalepMalzemeDetay)
                .Select(s => new TalepMalzemeDetayKontrolListDTO
                {
                    Id = s.Id,
                    Ad = s.TalepMalzemeDetay.Ad,
                    BirimFiyat = s.TalepMalzemeDetay.BirimFiyat,
                    EnumParaBirimAd = s.TalepMalzemeDetay.EnumParaBirim.ToString(),
                    Miktar = Convert.ToDouble(s.YeniDeger - s.MevcutDeger),
                    MalzemeBirimAd = s.TalepMalzemeDetay.EnumBirim.ToString(),
                    EnumTalepMalzemeDetayDurum = s.TalepMalzemeDetay.EnumTalepMalzemeDetayDurum,
                    TalepMalzemeDetayDurumAd = BaseEnum.GetEnumTalepMalzemeDetayDurumName(s.TalepMalzemeDetay.EnumTalepMalzemeDetayDurum),
                    //TalepMalzemeDetayDurumAd = s.TalepMalzemeDetay.EnumTalepMalzemeDetayDurum.ToString(),
                    Kalan = Convert.ToDouble(s.TalepMalzemeDetay.Miktar - s.YeniDeger),
                    Tarih = s.EklemeTarih
                })
                .ToListAsync(cancellationToken);
                // Aynı malzemeler group by yapılacak !
            }
            catch (Exception e)
            {

                throw;
            }
            return datas;
        }
    }
}
