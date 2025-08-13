using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemeDetays;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TeknikOfisSatinalmaService : ITeknikOfisSatinalmaService
    {
        private readonly IPozMetrajReadRepository _pozMetrajReadRepository;
        private readonly IPozMetrajWriteRepository _pozMetrajWriteRepository;
        private readonly ITalepReadRepository _talepReadRepository;
        private readonly ITalepWriteRepository _talepWriteRepository;
        private readonly ITalepMalzemeReadRepository _talepMalzemeReadRepository;
        private readonly ITalepMalzemeWriteRepository _talepMalzemeWriteRepository;
        private readonly ITalepMalzemeDetayReadRepository _talepMalzemeDetayReadRepository;
        private readonly ITalepTeklifReadRepository _talepTeklifReadRepository;

        public TeknikOfisSatinalmaService(
            IPozMetrajReadRepository pozMetrajReadRepository,
            IPozMetrajWriteRepository pozMetrajWriteRepository,
            ITalepReadRepository talepReadRepository,
            ITalepWriteRepository talepWriteRepository,
            ITalepMalzemeReadRepository talepMalzemeReadRepository,
            ITalepMalzemeWriteRepository talepMalzemeWriteRepository,
            ITalepMalzemeDetayReadRepository talepMalzemeDetayReadRepository,
            ITalepTeklifReadRepository talepTeklifReadRepository)
        {
            _pozMetrajReadRepository = pozMetrajReadRepository;
            _pozMetrajWriteRepository = pozMetrajWriteRepository;
            _talepReadRepository = talepReadRepository;
            _talepWriteRepository = talepWriteRepository;
            _talepMalzemeReadRepository = talepMalzemeReadRepository;
            _talepMalzemeWriteRepository = talepMalzemeWriteRepository;
            _talepMalzemeDetayReadRepository = talepMalzemeDetayReadRepository;
            _talepTeklifReadRepository = talepTeklifReadRepository;
        }

        public async Task<List<PozMetrajTalepVM>> CreateTalepFromPozMetrajAsync(List<long> pozMetrajIds, CancellationToken cancellationToken)
        {
            var result = new List<PozMetrajTalepVM>();

            if (pozMetrajIds == null || !pozMetrajIds.Any())
                return result;

            // Get PozMetraj items
            var pozMetrajs = await _pozMetrajReadRepository
                .GetWhere(p => pozMetrajIds.Contains(p.Id) && p.Durum == CommonStatus.Active)
                .Include(p => p.YaklasikMaliyet)
                .ThenInclude(y => y.Proje)
                .Include(p => p.Poz)
                .ToListAsync(cancellationToken);

            if (!pozMetrajs.Any())
                return result;

            // Group by YaklasikMaliyetId to ensure all are from the same project
            var yaklasikMaliyetGroups = pozMetrajs.GroupBy(p => p.YaklasikMaliyetId).ToList();

            foreach (var group in yaklasikMaliyetGroups)
            {
                var yaklasikMaliyetId = group.Key;
                var firstItem = group.First();
                var proje = firstItem.YaklasikMaliyet.Proje;
                var santiyeId = proje.SantiyeId ?? 0;

                // Create a procurement request (Talep)
                var talep = new Talep
                {
                    // Note: Talep does not have ProjeId according to the domain model,
                    // we'll use SantiyeId from project instead
                    SantiyeId = santiyeId,
                    No = $"TLP-YM-{DateTime.Now:yyyyMMdd}-{yaklasikMaliyetId}",
                    Ad = $"Yaklaşık Maliyet İçin Satınalma Talebi - {proje.ProjeAdi}",
                    Aciklama = $"Yaklaşık maliyet hesaplaması için fiyat talebi",
                    Tarih = DateTime.Now,
                    SonTarih = DateTime.Now.AddDays(7), // Give 7 days for response
                    EnumTalepDurum = EnumTalepDurum.Talep,
                    EnumTalepTip = EnumTalepTip.TLP,
                    Durum = CommonStatus.Active,
                    EklemeTarih = DateTime.Now
                };

                (bool talepResult, Talep talepEntity) = await _talepWriteRepository.InsertAsync(talep, cancellationToken);

                if (!talepResult)
                    continue;

                await _talepWriteRepository.SaveAsync();

                // Update PozMetraj items with the talep reference
                foreach (var pozMetraj in group)
                {
                    pozMetraj.TalepId = talepEntity.Id;
                    pozMetraj.IsSatinalmaGonderildi = true;
                    pozMetraj.GuncellemeTarih = DateTime.Now;

                    await _pozMetrajWriteRepository.UpdateAsync(pozMetraj);

                    // Create TalepMalzeme records for each PozMetraj
                    var talepMalzeme = new TalepMalzeme
                    {
                        TalepId = talepEntity.Id,
                        MalzemeId = 0, // No direct malzeme link in poz
                        Ad = pozMetraj.ImalatinCinsi,
                        Kod = pozMetraj.PozNo,
                        Aciklama = pozMetraj.Mahal,
                        Miktar = (double)pozMetraj.Miktar,
                        EnumBirim = pozMetraj.EnumBirim,
                        EnumMalzemeDurum = EnumMalzemeDurum.Bekliyor,
                        Durum = CommonStatus.Active,
                        EklemeTarih = DateTime.Now
                    };

                    (bool talepMalzemeResult, TalepMalzeme talepMalzemeEntity) =
                        await _talepMalzemeWriteRepository.InsertAsync(talepMalzeme, cancellationToken);

                    if (talepMalzemeResult)
                    {
                        await _talepMalzemeWriteRepository.SaveAsync();

                        // Add to result list
                        result.Add(new PozMetrajTalepVM
                        {
                            PozMetrajId = pozMetraj.Id,
                            TalepId = talepEntity.Id,
                            TalepNo = talepEntity.No,
                            TalepMalzemeId = talepMalzemeEntity.Id,
                            SatinalmaIscilik = 0,
                            SatinalmaNakliye = 0,
                            SatinalmaMontaj = 0,
                            SatinalmaToplamFiyat = 0
                        });
                    }
                }
            }

            await _pozMetrajWriteRepository.SaveAsync();

            return result;
        }

        public async Task<List<PozMetrajTalepVM>> GetPozMetrajTalepsAsync(long talepId, CancellationToken cancellationToken)
        {
            var result = new List<PozMetrajTalepVM>();

            // Get the talep
            var talep = await _talepReadRepository.GetWhere(t => t.Id == talepId && t.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (talep == null)
                return result;

            // Get PozMetraj items linked to this talep
            var pozMetrajs = await _pozMetrajReadRepository
                .GetWhere(p => p.TalepId == talepId && p.Durum == CommonStatus.Active)
                .ToListAsync(cancellationToken);

            // Get TalepMalzeme items for this talep
            var talepMalzemes = await _talepMalzemeReadRepository
                .GetWhere(tm => tm.TalepId == talepId && tm.Durum == CommonStatus.Active)
                .ToListAsync(cancellationToken);

            // Create response items
            foreach (var pozMetraj in pozMetrajs)
            {
                // Find matching TalepMalzeme by code/name
                var talepMalzeme = talepMalzemes.FirstOrDefault(tm =>
                    tm.Kod == pozMetraj.PozNo &&
                    tm.Ad == pozMetraj.ImalatinCinsi);

                if (talepMalzeme == null)
                    continue;

                result.Add(new PozMetrajTalepVM
                {
                    PozMetrajId = pozMetraj.Id,
                    TalepId = talepId,
                    TalepNo = talep.No,
                    TalepMalzemeId = talepMalzeme.Id,
                    SatinalmaIscilik = pozMetraj.SatinalmaIscilik ?? 0,
                    SatinalmaNakliye = pozMetraj.SatinalmaNakliye ?? 0,
                    SatinalmaMontaj = pozMetraj.SatinalmaMontaj ?? 0,
                    SatinalmaToplamFiyat = pozMetraj.SatinalmaToplamFiyat ?? 0
                });
            }

            return result;
        }

        public async Task<bool> UpdatePozMetrajPricesFromTeklifAsync(long talepTeklifId, CancellationToken cancellationToken)
        {
            // Get the selected offer
            var talepTeklif = await _talepTeklifReadRepository.GetWhere(tt => tt.Id == talepTeklifId && tt.Durum == CommonStatus.Active)
                .Include(tt => tt.Talep)
                .Include(tt => tt.TalepMalzemeDetays)
                .ThenInclude(tmd => tmd.TalepMalzeme)
                .FirstOrDefaultAsync(cancellationToken);

            if (talepTeklif == null)
                return false;

            var talepId = talepTeklif.TalepId;

            // Get PozMetraj items linked to this talep
            var pozMetrajs = await _pozMetrajReadRepository
                .GetWhere(p => p.TalepId == talepId && p.Durum == CommonStatus.Active)
                .ToListAsync(cancellationToken);

            if (!pozMetrajs.Any())
                return false;

            // Get TalepMalzeme items for this talep
            var talepMalzemes = await _talepMalzemeReadRepository
                .GetWhere(tm => tm.TalepId == talepId && tm.Durum == CommonStatus.Active)
                .ToListAsync(cancellationToken);

            // Update PozMetraj items with offer prices
            bool updatedAny = false;

            foreach (var pozMetraj in pozMetrajs)
            {
                // Find matching TalepMalzeme by code/name
                var talepMalzeme = talepMalzemes.FirstOrDefault(tm =>
                    tm.Kod == pozMetraj.PozNo &&
                    tm.Ad == pozMetraj.ImalatinCinsi);

                if (talepMalzeme == null)
                    continue;

                // Find matching TalepMalzemeDetay in the selected offer 
                var talepMalzemeDetay = talepTeklif.TalepMalzemeDetays.FirstOrDefault(tmd =>
                    tmd.TalepMalzeme.Id == talepMalzeme.Id &&
                    tmd.Durum == CommonStatus.Active);

                if (talepMalzemeDetay == null)
                    continue;

                // Update PozMetraj with offer prices
                pozMetraj.SatinalmaIscilik = (decimal)(talepMalzemeDetay.BirimFiyat * 0.3); // Assume 30% is labor
                pozMetraj.SatinalmaNakliye = (decimal)(talepMalzemeDetay.BirimFiyat * 0.1); // Assume 10% is transportation
                pozMetraj.SatinalmaMontaj = (decimal)(talepMalzemeDetay.BirimFiyat * 0.1); // Assume 10% is installation
                pozMetraj.SatinalmaToplamFiyat = (decimal)talepMalzemeDetay.BirimFiyat;
                pozMetraj.GuncellemeTarih = DateTime.Now;

                await _pozMetrajWriteRepository.UpdateAsync(pozMetraj);
                updatedAny = true;
            }

            if (updatedAny)
                await _pozMetrajWriteRepository.SaveAsync();

            return updatedAny;
        }
    }
}