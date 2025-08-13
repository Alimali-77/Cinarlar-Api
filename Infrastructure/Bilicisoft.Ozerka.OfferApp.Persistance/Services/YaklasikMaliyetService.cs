// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Services\YaklasikMaliyetService.cs (UPDATED)
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.DigerGiders;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Projes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.YaklasikMaliyets;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class YaklasikMaliyetService : IYaklasikMaliyetService
    {
        private readonly IYaklasikMaliyetReadRepository _yaklasikMaliyetReadRepository;
        private readonly IYaklasikMaliyetWriteRepository _yaklasikMaliyetWriteRepository;
        private readonly IPozMetrajReadRepository _pozMetrajReadRepository;
        private readonly IDigerGiderReadRepository _digerGiderReadRepository;
        private readonly IDigerGiderWriteRepository _digerGiderWriteRepository;
        private readonly IProjeReadRepository _projeReadRepository;
        private readonly IMapper _mapper;

        public YaklasikMaliyetService(
            IYaklasikMaliyetReadRepository yaklasikMaliyetReadRepository,
            IYaklasikMaliyetWriteRepository yaklasikMaliyetWriteRepository,
            IPozMetrajReadRepository pozMetrajReadRepository,
            IDigerGiderReadRepository digerGiderReadRepository,
            IDigerGiderWriteRepository digerGiderWriteRepository,
            IProjeReadRepository projeReadRepository,
            IMapper mapper)
        {
            _yaklasikMaliyetReadRepository = yaklasikMaliyetReadRepository;
            _yaklasikMaliyetWriteRepository = yaklasikMaliyetWriteRepository;
            _pozMetrajReadRepository = pozMetrajReadRepository;
            _digerGiderReadRepository = digerGiderReadRepository;
            _digerGiderWriteRepository = digerGiderWriteRepository;
            _projeReadRepository = projeReadRepository;
            _mapper = mapper;
        }

        public async Task<(int totalCount, List<YaklasikMaliyet> datas)> GetFilterAsync(
            int page, int size, long projeId, string query, CancellationToken cancellationToken)
        {
            try
            {
                var filteredQuery = _yaklasikMaliyetReadRepository.GetAll(false)
                    .Include(y => y.Proje)
                    .Where(y => y.Durum == CommonStatus.Active);

                if (projeId > 0)
                {
                    filteredQuery = filteredQuery.Where(y => y.ProjeId == projeId);
                }

                if (!string.IsNullOrWhiteSpace(query))
                {
                    query = query.ToLower();
                    filteredQuery = filteredQuery.Where(y =>
                        y.Ad.ToLower().Contains(query) ||
                        y.Aciklama.ToLower().Contains(query) ||
                        (y.Proje != null && y.Proje.ProjeAdi.ToLower().Contains(query)));
                }

                var totalCount = await filteredQuery.CountAsync(cancellationToken);

                if (page <= 0) page = 1;
                if (size <= 0) size = 10;

                var datas = await filteredQuery
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToListAsync(cancellationToken);

                return (totalCount, datas);
            }
            catch
            {
                return (0, new List<YaklasikMaliyet>());
            }
        }

        public async Task<YaklasikMaliyet> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var yaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == id)
                    .Include(y => y.Proje)
                    .Include(y => y.PozMetrajs.Where(p => p.Durum == CommonStatus.Active))
                    .Include(y => y.DigerGiders.Where(d => d.Durum == CommonStatus.Active))
                    .FirstOrDefaultAsync(cancellationToken);

                return yaklasikMaliyet;
            }
            catch
            {
                return null;
            }
        }

        public async Task<(bool result, long id)> CreateAsync(YaklasikMaliyet model, CancellationToken cancellationToken)
        {
            try
            {
                var proje = await _projeReadRepository.GetWhere(p => p.Id == model.ProjeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null || proje.EnumProjeDurum != EnumProjeDurum.Onaylandi)
                    return (false, 0);

                model.Durum = CommonStatus.Active;
                model.EklemeTarih = DateTime.Now;
                model.ToplamMaliyet = 0;
                model.MuteahhitKarTutari = 0;
                model.GenelToplam = 0;
                model.Ad = model.Ad?.Trim() ?? "";
                model.Aciklama = model.Aciklama?.Trim() ?? "";

                (bool result, YaklasikMaliyet entity) = await _yaklasikMaliyetWriteRepository.InsertAsync(model, cancellationToken);

                if (result)
                {
                    await _yaklasikMaliyetWriteRepository.SaveAsync();
                    return (true, entity.Id);
                }

                return (false, 0);
            }
            catch
            {
                return (false, 0);
            }
        }

        public async Task<bool> UpdateAsync(YaklasikMaliyet model, CancellationToken cancellationToken)
        {
            try
            {
                var existingYaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == model.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingYaklasikMaliyet == null)
                    return false;

                existingYaklasikMaliyet.Ad = model.Ad?.Trim() ?? "";
                existingYaklasikMaliyet.Aciklama = model.Aciklama?.Trim() ?? "";
                existingYaklasikMaliyet.MuteahhitKarOrani = model.MuteahhitKarOrani;
                existingYaklasikMaliyet.GuncellemeTarih = DateTime.Now;

                await RecalculateTotalsAsync(existingYaklasikMaliyet.Id, cancellationToken);

                bool result = await _yaklasikMaliyetWriteRepository.UpdateAsync(existingYaklasikMaliyet);

                if (result)
                    await _yaklasikMaliyetWriteRepository.SaveAsync();

                return result;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<DigerGider>> GetDigerGidersAsync(long yaklasikMaliyetId, EnumGiderTuru? giderTuru, CancellationToken cancellationToken)
        {
            try
            {
                var query = _digerGiderReadRepository
                    .GetWhere(d =>
                        d.YaklasikMaliyetId == yaklasikMaliyetId &&
                        d.Durum == CommonStatus.Active);

                if (giderTuru.HasValue)
                {
                    query = query.Where(d => d.EnumGiderTuru == giderTuru.Value);
                }

                var result = await query.ToListAsync(cancellationToken);
                return result ?? new List<DigerGider>();
            }
            catch
            {
                return new List<DigerGider>();
            }
        }

        public async Task<(bool result, long id)> CreateDigerGiderAsync(DigerGider model, CancellationToken cancellationToken)
        {
            try
            {
                var yaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == model.YaklasikMaliyetId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (yaklasikMaliyet == null)
                    return (false, 0);

                model.GiderAdi = model.GiderAdi?.Trim() ?? "";
                model.GiderKodu = model.GiderKodu?.Trim() ?? "";
                model.Durum = CommonStatus.Active;
                model.EklemeTarih = DateTime.Now;
                model.Tutar = model.Adet * model.BirimFiyat * model.Sure;

                (bool result, DigerGider entity) = await _digerGiderWriteRepository.InsertAsync(model, cancellationToken);

                if (result)
                {
                    await _digerGiderWriteRepository.SaveAsync();
                    await RecalculateTotalsAsync(model.YaklasikMaliyetId, cancellationToken);
                    return (true, entity.Id);
                }

                return (false, 0);
            }
            catch
            {
                return (false, 0);
            }
        }

        public async Task<bool> UpdateDigerGiderAsync(DigerGider model, CancellationToken cancellationToken)
        {
            try
            {
                var existingDigerGider = await _digerGiderReadRepository.GetWhere(d => d.Id == model.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingDigerGider == null)
                    return false;

                existingDigerGider.EnumGiderTuru = model.EnumGiderTuru;
                existingDigerGider.GiderAdi = model.GiderAdi?.Trim() ?? "";
                existingDigerGider.GiderKodu = model.GiderKodu?.Trim() ?? "";
                existingDigerGider.EnumBirim = model.EnumBirim;
                existingDigerGider.Adet = model.Adet;
                existingDigerGider.BirimFiyat = model.BirimFiyat;
                existingDigerGider.Sure = model.Sure;
                existingDigerGider.GuncellemeTarih = DateTime.Now;
                existingDigerGider.Tutar = existingDigerGider.Adet * existingDigerGider.BirimFiyat * existingDigerGider.Sure;

                bool result = await _digerGiderWriteRepository.UpdateAsync(existingDigerGider);

                if (result)
                {
                    await _digerGiderWriteRepository.SaveAsync();
                    await RecalculateTotalsAsync(existingDigerGider.YaklasikMaliyetId, cancellationToken);
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteDigerGiderAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var digerGider = await _digerGiderReadRepository.GetWhere(d => d.Id == id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (digerGider == null)
                    return false;

                long yaklasikMaliyetId = digerGider.YaklasikMaliyetId;

                digerGider.Durum = CommonStatus.Deactive;
                digerGider.GuncellemeTarih = DateTime.Now;

                bool result = await _digerGiderWriteRepository.UpdateAsync(digerGider);

                if (result)
                {
                    await _digerGiderWriteRepository.SaveAsync();
                    await RecalculateTotalsAsync(yaklasikMaliyetId, cancellationToken);
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<YaklasikMaliyetOzetVM> GetYaklasikMaliyetOzetAsync(long yaklasikMaliyetId, CancellationToken cancellationToken)
        {
            try
            {
                var yaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == yaklasikMaliyetId)
                    .Include(y => y.PozMetrajs.Where(p => p.Durum == CommonStatus.Active))
                    .ThenInclude(p => p.IsGrubu)
                    .FirstOrDefaultAsync(cancellationToken);

                if (yaklasikMaliyet == null)
                    return CreateDefaultYaklasikMaliyetOzet();

                var pozMetrajs = yaklasikMaliyet.PozMetrajs ?? new List<PozMetraj>();
                var projePozSayisi = pozMetrajs.Count;
                var mahals = pozMetrajs.Select(p => p.Mahal).Where(m => !string.IsNullOrEmpty(m)).Distinct().ToList();
                var projeMahalSayisi = mahals.Count;
                var metrajGirilmeyenMahalSayisi = mahals.Count(m => !pozMetrajs.Any(p => p.Mahal == m && p.Miktar > 0));
                var mahaldekiPozSayisi = pozMetrajs.Count;
                var mahaldekiMiktariSifirOlanPozSayisi = pozMetrajs.Count(p => p.Miktar == 0);

                // These calculations would need to be handled by PozMetrajService or through dependency injection
                var assignedPozCount = 0; // TODO: Calculate via AltYuklenici service
                var bostaPozSayisi = projePozSayisi - assignedPozCount;

                var isGrubuOzetleri = new List<IsGrubuMaliyetOzetVM>(); // TODO: Get from PozMetrajService

                var insaatVeAltyapiTutar = isGrubuOzetleri
                    .Where(o => o.IsGrubuAd.Contains("İnşaat") || o.IsGrubuAd.Contains("Altyapı"))
                    .Sum(o => o.ToplamMaliyet);

                var mekanikTutar = isGrubuOzetleri
                    .Where(o => o.IsGrubuAd.Contains("Mekanik") || o.IsGrubuAd.Contains("Elektrik"))
                    .Sum(o => o.ToplamMaliyet);

                return new YaklasikMaliyetOzetVM
                {
                    ProjePozSayisi = projePozSayisi,
                    ProjeMahalSayisi = projeMahalSayisi,
                    MetrajGirilmeyenMahalSayisi = metrajGirilmeyenMahalSayisi,
                    MahaldekiPozSayisi = mahaldekiPozSayisi,
                    MahaldekiMiktariSifirOlanPozSayisi = mahaldekiMiktariSifirOlanPozSayisi,
                    AltYukleniciyeAtananPozSayisi = assignedPozCount,
                    BostaPozSayisi = bostaPozSayisi,
                    InsaatVeAltyapiImalatlariToplamTutar = insaatVeAltyapiTutar,
                    MekanikImalatlarToplamTutar = mekanikTutar,
                    InsaatMekanikAltyapiPursantajToplam = 100m,
                    InsaatMekanikAltyapiMaliyetToplam = yaklasikMaliyet.ToplamMaliyet,
                    IsGrubuOzetleri = isGrubuOzetleri
                };
            }
            catch
            {
                return CreateDefaultYaklasikMaliyetOzet();
            }
        }

        public async Task<PursantajTablosuVM> GetPursantajTablosuAsync(long yaklasikMaliyetId, CancellationToken cancellationToken)
        {
            try
            {
                var yaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == yaklasikMaliyetId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (yaklasikMaliyet == null)
                    return CreateDefaultPursantajTablosu();

                var isGrubuPursantajlari = new List<IsGrubuPursantajVM>(); // TODO: Get from PozMetrajService

                var insaatYuzdesi = isGrubuPursantajlari
                    .Where(p => p.IsGrubuAd.Contains("İnşaat"))
                    .Sum(p => p.Yuzde);

                var makinaYuzdesi = isGrubuPursantajlari
                    .Where(p => p.IsGrubuAd.Contains("Makina") || p.IsGrubuAd.Contains("Mekanik"))
                    .Sum(p => p.Yuzde);

                var elektrikYuzdesi = isGrubuPursantajlari
                    .Where(p => p.IsGrubuAd.Contains("Elektrik"))
                    .Sum(p => p.Yuzde);

                var altyapiYuzdesi = isGrubuPursantajlari
                    .Where(p => p.IsGrubuAd.Contains("Altyapı"))
                    .Sum(p => p.Yuzde);

                return new PursantajTablosuVM
                {
                    InsaatYuzdesi = insaatYuzdesi,
                    MakinaTesisatiYuzdesi = makinaYuzdesi,
                    ElektrikYuzdesi = elektrikYuzdesi,
                    AltyapiYuzdesi = altyapiYuzdesi,
                    IsGrubuPursantajlari = isGrubuPursantajlari
                };
            }
            catch
            {
                return CreateDefaultPursantajTablosu();
            }
        }

        private YaklasikMaliyetOzetVM CreateDefaultYaklasikMaliyetOzet()
        {
            return new YaklasikMaliyetOzetVM
            {
                ProjePozSayisi = 0,
                ProjeMahalSayisi = 0,
                MetrajGirilmeyenMahalSayisi = 0,
                MahaldekiPozSayisi = 0,
                MahaldekiMiktariSifirOlanPozSayisi = 0,
                AltYukleniciyeAtananPozSayisi = 0,
                BostaPozSayisi = 0,
                InsaatVeAltyapiImalatlariToplamTutar = 0,
                MekanikImalatlarToplamTutar = 0,
                InsaatMekanikAltyapiPursantajToplam = 0,
                InsaatMekanikAltyapiMaliyetToplam = 0,
                IsGrubuOzetleri = new List<IsGrubuMaliyetOzetVM>()
            };
        }

        private PursantajTablosuVM CreateDefaultPursantajTablosu()
        {
            return new PursantajTablosuVM
            {
                InsaatYuzdesi = 0,
                MakinaTesisatiYuzdesi = 0,
                ElektrikYuzdesi = 0,
                AltyapiYuzdesi = 0,
                IsGrubuPursantajlari = new List<IsGrubuPursantajVM>()
            };
        }

        // UPDATED: Recalculate totals with CORRECTED logic - Müteahhit Kârı ONLY on Yaklaşık Maliyet portion
        private async Task RecalculateTotalsAsync(long yaklasikMaliyetId, CancellationToken cancellationToken)
        {
            try
            {
                var yaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == yaklasikMaliyetId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (yaklasikMaliyet == null)
                    return;

                // Get all active pozmetrajs for this yaklaşık maliyet
                var pozMetrajs = await _pozMetrajReadRepository
                    .GetWhere(p => p.YaklasikMaliyetId == yaklasikMaliyetId && p.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                // Calculate separate totals for YaklasikMaliyet and HamMaliyet
                var pozMetrajYaklasikMaliyetTotal = pozMetrajs.Sum(p => p.ToplamYaklasikMaliyet ?? 0);
                var pozMetrajHamMaliyetTotal = pozMetrajs.Sum(p => p.ToplamHamMaliyet ?? 0);
                var pozMetrajToplamTutar = pozMetrajYaklasikMaliyetTotal + pozMetrajHamMaliyetTotal;

                // Get DigerGider total (NO change needed here - DigerGider doesn't get Müteahhit Kârı)
                var digerGiderTotal = await _digerGiderReadRepository
                    .GetWhere(d => d.YaklasikMaliyetId == yaklasikMaliyetId && d.Durum == CommonStatus.Active)
                    .SumAsync(d => d.Tutar, cancellationToken);

                // ToplamMaliyet = PozMetraj combined totals + DigerGider totals
                yaklasikMaliyet.ToplamMaliyet = pozMetrajToplamTutar + digerGiderTotal;

                // MuteahhitKarTutari should ONLY be calculated on YaklasikMaliyet portion
                // NOT on HamMaliyet and NOT on DigerGider
                yaklasikMaliyet.MuteahhitKarTutari = pozMetrajYaklasikMaliyetTotal * (yaklasikMaliyet.MuteahhitKarOrani / 100m);

                // GenelToplam = ToplamMaliyet + MuteahhitKarTutari
                // Note: MuteahhitKarTutari is now ONLY calculated on YaklasikMaliyet portion
                yaklasikMaliyet.GenelToplam = yaklasikMaliyet.ToplamMaliyet + yaklasikMaliyet.MuteahhitKarTutari;
                yaklasikMaliyet.GuncellemeTarih = DateTime.Now;

                Console.WriteLine($"=== YAKLASIK MALIYET RECALCULATION SUMMARY ===");
                Console.WriteLine($"PozMetraj YaklasikMaliyet Total: {pozMetrajYaklasikMaliyetTotal:C}");
                Console.WriteLine($"PozMetraj HamMaliyet Total: {pozMetrajHamMaliyetTotal:C}");
                Console.WriteLine($"PozMetraj Combined Total: {pozMetrajToplamTutar:C}");
                Console.WriteLine($"DigerGider Total: {digerGiderTotal:C}");
                Console.WriteLine($"ToplamMaliyet (PozMetraj Combined + DigerGider): {yaklasikMaliyet.ToplamMaliyet:C}");
                Console.WriteLine($"MuteahhitKarTutari (ONLY on YaklasikMaliyet @ {yaklasikMaliyet.MuteahhitKarOrani}%): {yaklasikMaliyet.MuteahhitKarTutari:C}");
                Console.WriteLine($"GenelToplam: {yaklasikMaliyet.GenelToplam:C}");

                await _yaklasikMaliyetWriteRepository.UpdateAsync(yaklasikMaliyet);
                await _yaklasikMaliyetWriteRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in RecalculateTotalsAsync: {ex.Message}");
                // Ignore recalculation errors to prevent cascading failures
            }
        }
    }
}