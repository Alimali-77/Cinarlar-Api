// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Services\PozMetrajService.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.AltYukleniciPozAtamas;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.AltYukleniciSozlesmes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.IsGrubus;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Pozs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Projes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.YaklasikMaliyets;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using OfficeOpenXml;
using System.Globalization;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class PozMetrajService : IPozMetrajService
    {
        private readonly IPozMetrajReadRepository _pozMetrajReadRepository;
        private readonly IPozMetrajWriteRepository _pozMetrajWriteRepository;
        private readonly IYaklasikMaliyetReadRepository _yaklasikMaliyetReadRepository;
        private readonly IYaklasikMaliyetWriteRepository _yaklasikMaliyetWriteRepository;
        private readonly IAltYukleniciSozlesmeReadRepository _altYukleniciSozlesmeReadRepository;
        private readonly IAltYukleniciSozlesmeWriteRepository _altYukleniciSozlesmeWriteRepository;
        private readonly IProjeReadRepository _projeReadRepository;
        private readonly IPozReadRepository _pozReadRepository;
        private readonly ITalepReadRepository _talepReadRepository;
        private readonly ITalepWriteRepository _talepWriteRepository;
        private readonly ITalepMalzemeWriteRepository _talepMalzemeWriteRepository;
        private readonly IAltYukleniciPozAtamaReadRepository _altYukleniciPozAtamaReadRepository;
        private readonly IIsGrubuReadRepository _isGrubuReadRepository;
        private readonly IIsGrubuService _isGrubuService;
        private readonly IMapper _mapper;

        public PozMetrajService(
            IPozMetrajReadRepository pozMetrajReadRepository,
            IPozMetrajWriteRepository pozMetrajWriteRepository,
            IYaklasikMaliyetReadRepository yaklasikMaliyetReadRepository,
            IYaklasikMaliyetWriteRepository yaklasikMaliyetWriteRepository,
            IAltYukleniciSozlesmeReadRepository altYukleniciSozlesmeReadRepository,
            IAltYukleniciSozlesmeWriteRepository altYukleniciSozlesmeWriteRepository,
            IProjeReadRepository projeReadRepository,
            IPozReadRepository pozReadRepository,
            ITalepReadRepository talepReadRepository,
            ITalepWriteRepository talepWriteRepository,
            ITalepMalzemeWriteRepository talepMalzemeWriteRepository,
            IAltYukleniciPozAtamaReadRepository altYukleniciPozAtamaReadRepository,
            IIsGrubuReadRepository isGrubuReadRepository,
            IIsGrubuService isGrubuService,
            IMapper mapper)
        {
            _pozMetrajReadRepository = pozMetrajReadRepository;
            _pozMetrajWriteRepository = pozMetrajWriteRepository;
            _yaklasikMaliyetReadRepository = yaklasikMaliyetReadRepository;
            _yaklasikMaliyetWriteRepository = yaklasikMaliyetWriteRepository;
            _altYukleniciSozlesmeReadRepository = altYukleniciSozlesmeReadRepository;
            _altYukleniciSozlesmeWriteRepository = altYukleniciSozlesmeWriteRepository;
            _projeReadRepository = projeReadRepository;
            _pozReadRepository = pozReadRepository;
            _talepReadRepository = talepReadRepository;
            _talepWriteRepository = talepWriteRepository;
            _talepMalzemeWriteRepository = talepMalzemeWriteRepository;
            _altYukleniciPozAtamaReadRepository = altYukleniciPozAtamaReadRepository;
            _isGrubuReadRepository = isGrubuReadRepository;
            _isGrubuService = isGrubuService;
            _mapper = mapper;
        }

        // UPDATED: Müteahhit Kârı now applies to Ham Maliyet, not Yaklaşık Maliyet
        private static void CalculatePozMetrajCosts(PozMetraj pozMetraj, decimal muteahhitKarOrani = 0)
        {
            var miktar = pozMetraj.Miktar;
            var birimFiyat = pozMetraj.SecilenFiyat ?? pozMetraj.BirimFiyat;
            var iscilikNakliyeMontaj = pozMetraj.IscilikNakliyeMontaj ?? 0;
            var malzeme = pozMetraj.Malzeme ?? 0;

            // 1. Toplam Yaklaşık Maliyet = miktar * birimFiyat (NO contractor profit)
            pozMetraj.ToplamYaklasikMaliyet = miktar * birimFiyat;

            // 2. Toplam Ham Maliyet = miktar * (işçilikNakliyeMontaj + malzeme) (NO contractor profit yet)
            pozMetraj.ToplamHamMaliyet = miktar * (iscilikNakliyeMontaj + malzeme);

            // 3. Müteahhit Kârı = ONLY on ToplamHamMaliyet AND ONLY for YaklasikMaliyet type
            if (pozMetraj.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet)
            {
                pozMetraj.MuteahhitKari = pozMetraj.ToplamHamMaliyet * (muteahhitKarOrani / 100m);
            }
            else
            {
                pozMetraj.MuteahhitKari = 0; // No contractor profit for AltYukleniciSozlesme
            }

            // 4. Toplam Ham Maliyet with Kâr = Ham Maliyet + Müteahhit Kârı
            pozMetraj.ToplamHamMaliyetWithKar = pozMetraj.ToplamHamMaliyet + pozMetraj.MuteahhitKari;

            // NO MORE ToplamTutar - Yaklaşık and Ham are separate!

            Console.WriteLine($"PozMetraj Cost Calculation - Type: {pozMetraj.EnumPozMetrajTuru}, Miktar: {miktar}, BirimFiyat: {birimFiyat}");
            Console.WriteLine($"IscilikNakliyeMontaj: {iscilikNakliyeMontaj}, Malzeme: {malzeme}");
            Console.WriteLine($"ToplamYaklasikMaliyet: {pozMetraj.ToplamYaklasikMaliyet} (NO Kâr)");
            Console.WriteLine($"ToplamHamMaliyet: {pozMetraj.ToplamHamMaliyet} (NO Kâr)");
            Console.WriteLine($"MuteahhitKari: {pozMetraj.MuteahhitKari} (ON HAM MALIYET @ {muteahhitKarOrani}%)");
            Console.WriteLine($"ToplamHamMaliyetWithKar: {pozMetraj.ToplamHamMaliyetWithKar}");
        }

        public async Task<List<PozMetraj>> GetPozMetrajsAsync(PozMetrajFilterModel filterModel, CancellationToken cancellationToken)
        {
            try
            {
                var query = _pozMetrajReadRepository.GetAll(false)
                    .Where(p => p.Durum == CommonStatus.Active);

                // NEW: Filter by PozMetrajTuru if specified
                if (filterModel.EnumPozMetrajTuru.HasValue)
                {
                    query = query.Where(p => p.EnumPozMetrajTuru == filterModel.EnumPozMetrajTuru.Value);
                }

                // UPDATED: Flexible parent filtering
                if (filterModel.YaklasikMaliyetId.HasValue && filterModel.YaklasikMaliyetId.Value > 0)
                {
                    query = query.Where(p => p.YaklasikMaliyetId == filterModel.YaklasikMaliyetId.Value);
                }

                // NEW: AltYukleniciSozlesme filtering
                if (filterModel.AltYukleniciSozlesmeId.HasValue && filterModel.AltYukleniciSozlesmeId.Value > 0)
                {
                    query = query.Where(p => p.AltYukleniciSozlesmeId == filterModel.AltYukleniciSozlesmeId.Value);
                }

                if (filterModel.IsGrubuId.HasValue && filterModel.IsGrubuId.Value > 0)
                {
                    if (filterModel.IncludeChildGroups)
                    {
                        var allChildren = await _isGrubuService.GetAllChildrenRecursiveAsync(filterModel.IsGrubuId.Value, cancellationToken);
                        var allIds = allChildren.Select(x => x.Id).ToList();
                        allIds.Add(filterModel.IsGrubuId.Value);

                        query = query.Where(p => p.IsGrubuId.HasValue && allIds.Contains(p.IsGrubuId.Value));
                    }
                    else
                    {
                        query = query.Where(p => p.IsGrubuId == filterModel.IsGrubuId.Value);
                    }
                }

                if (!string.IsNullOrWhiteSpace(filterModel.Mahal))
                {
                    query = query.Where(p => p.Mahal.ToLower().Contains(filterModel.Mahal.ToLower()));
                }

                if (filterModel.IsSatinalmaGonderildi.HasValue)
                {
                    query = query.Where(p => p.IsSatinalmaGonderildi == filterModel.IsSatinalmaGonderildi.Value);
                }

                var pozMetrajs = await query
                    .Include(p => p.Poz)
                    .Include(p => p.IsGrubu)
                    .Include(p => p.YaklasikMaliyet)
                    .Include(p => p.AltYukleniciSozlesme)
                        .ThenInclude(a => a.Tedarikci)
                    .OrderBy(p => p.IsGrubu != null ? p.IsGrubu.FullPath : "")
                    .ThenBy(p => p.PozNo)
                    .ThenBy(p => p.Mahal)
                    .ToListAsync(cancellationToken);

                return pozMetrajs;
            }
            catch
            {
                return new List<PozMetraj>();
            }
        }

        public async Task<PozMetraj> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var pozMetraj = await _pozMetrajReadRepository.GetWhere(p => p.Id == id)
                    .Include(p => p.Poz)
                    .Include(p => p.IsGrubu)
                    .Include(p => p.YaklasikMaliyet)
                    .Include(p => p.AltYukleniciSozlesme)
                        .ThenInclude(a => a.Tedarikci)
                    .FirstOrDefaultAsync(cancellationToken);

                return pozMetraj;
            }
            catch
            {
                return null;
            }
        }

        public async Task<(bool result, long id)> CreatePozMetrajAsync(PozMetraj model, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine($"Creating PozMetraj with Type: {model.EnumPozMetrajTuru}");

                // NEW: Validation for correct parent configuration
                if (!model.IsValidConfiguration())
                {
                    Console.WriteLine("Invalid PozMetraj configuration - parent ID mismatch");
                    return (false, 0);
                }

                decimal muteahhitKarOrani = 0;

                // Get contractor profit rate based on type
                if (model.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet && model.YaklasikMaliyetId.HasValue)
                {
                    var yaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == model.YaklasikMaliyetId.Value)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (yaklasikMaliyet == null)
                        return (false, 0);

                    muteahhitKarOrani = yaklasikMaliyet.MuteahhitKarOrani;
                }
                else if (model.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme && model.AltYukleniciSozlesmeId.HasValue)
                {
                    var altYukleniciSozlesme = await _altYukleniciSozlesmeReadRepository.GetWhere(a => a.Id == model.AltYukleniciSozlesmeId.Value)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (altYukleniciSozlesme == null)
                        return (false, 0);

                    // No contractor profit for AltYukleniciSozlesme - keep at 0
                    muteahhitKarOrani = 0;
                }

                var userSelectedIsGrubuId = model.IsGrubuId;

                if (model.PozId.HasValue && model.PozId.Value > 0)
                {
                    var poz = await _pozReadRepository.GetWhere(p => p.Id == model.PozId.Value)
                        .Include(p => p.IsGrubu)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (poz == null)
                        return (false, 0);

                    model.PozNo = poz.PozNo ?? "";
                    model.ImalatinCinsi = poz.Tanimi ?? "";
                    model.EnumBirim = poz.EnumBirim;

                    if (!userSelectedIsGrubuId.HasValue)
                    {
                        model.IsGrubuId = poz.IsGrubuId;
                    }
                    else
                    {
                        model.IsGrubuId = userSelectedIsGrubuId;
                    }

                    if (model.BirimFiyat == 0)
                    {
                        model.BirimFiyat = poz.BirimFiyat;
                    }
                }
                else
                {
                    model.IsGrubuId = userSelectedIsGrubuId;
                }

                if (model.IsGrubuId.HasValue)
                {
                    var isGrubu = await _isGrubuReadRepository
                        .GetWhere(ig => ig.Id == model.IsGrubuId.Value && ig.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (isGrubu == null)
                    {
                        Console.WriteLine($"IsGrubu with ID {model.IsGrubuId.Value} not found or inactive");
                        return (false, 0);
                    }
                }

                model.PozNo = model.PozNo?.Trim() ?? "";
                model.ImalatinCinsi = model.ImalatinCinsi?.Trim() ?? "";
                model.Mahal = model.Mahal?.Trim() ?? "";
                model.Durum = CommonStatus.Active;
                model.EklemeTarih = DateTime.Now;

                if (model.SecilenFiyat == null || model.SecilenFiyat.Value <= 0)
                {
                    model.SecilenFiyat = model.BirimFiyat > 0 ? model.BirimFiyat : 1m;
                }

                // Apply cost calculation logic with contractor profit on HAM MALIYET
                CalculatePozMetrajCosts(model, muteahhitKarOrani);

                Console.WriteLine($"Creating PozMetraj with Type: {model.EnumPozMetrajTuru}, IsGrubuId: {model.IsGrubuId}");

                (bool result, PozMetraj entity) = await _pozMetrajWriteRepository.InsertAsync(model, cancellationToken);

                if (result)
                {
                    await _pozMetrajWriteRepository.SaveAsync();

                    // Notify appropriate parent for total recalculation
                    if (model.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet && model.YaklasikMaliyetId.HasValue)
                    {
                        await NotifyYaklasikMaliyetTotalChangeAsync(model.YaklasikMaliyetId.Value, cancellationToken);
                    }
                    else if (model.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme && model.AltYukleniciSozlesmeId.HasValue)
                    {
                        await NotifyAltYukleniciSozlesmeTotalChangeAsync(model.AltYukleniciSozlesmeId.Value, cancellationToken);
                    }

                    Console.WriteLine($"PozMetraj created successfully with ID: {entity.Id}, Type: {entity.EnumPozMetrajTuru}");
                    return (true, entity.Id);
                }

                return (false, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating PozMetraj: {ex.Message}");
                return (false, 0);
            }
        }

        public async Task<(bool result, string errorMessage)> UpdatePozMetrajAsync(PozMetraj model, CancellationToken cancellationToken)
        {
            try
            {
                var existingPozMetraj = await _pozMetrajReadRepository.GetWhere(p => p.Id == model.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingPozMetraj == null)
                {
                    return (false, $"PozMetraj with ID {model.Id} not found");
                }

                // NEW: Ensure type consistency
                if (model.EnumPozMetrajTuru != existingPozMetraj.EnumPozMetrajTuru)
                {
                    return (false, "PozMetraj type cannot be changed after creation");
                }

                // NEW: Validation for correct parent configuration
                if (!model.IsValidConfiguration())
                {
                    return (false, "Invalid PozMetraj configuration - parent ID mismatch");
                }

                var userSelectedIsGrubuId = model.IsGrubuId;

                if (userSelectedIsGrubuId.HasValue)
                {
                    var isGrubu = await _isGrubuReadRepository
                        .GetWhere(ig => ig.Id == userSelectedIsGrubuId.Value && ig.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (isGrubu == null)
                        return (false, "Invalid IsGrubu selected");
                }

                decimal muteahhitKarOrani = 0;

                // Get contractor profit rate based on type
                if (model.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet && model.YaklasikMaliyetId.HasValue)
                {
                    var yaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == model.YaklasikMaliyetId.Value)
                        .Select(y => new { y.MuteahhitKarOrani })
                        .FirstOrDefaultAsync(cancellationToken);

                    if (yaklasikMaliyet != null)
                    {
                        muteahhitKarOrani = yaklasikMaliyet.MuteahhitKarOrani;
                    }
                }
                // For AltYukleniciSozlesme, keep muteahhitKarOrani = 0

                // Update all fields
                existingPozMetraj.EnumPozMetrajTuru = model.EnumPozMetrajTuru;
                existingPozMetraj.YaklasikMaliyetId = model.YaklasikMaliyetId;
                existingPozMetraj.AltYukleniciSozlesmeId = model.AltYukleniciSozlesmeId;
                existingPozMetraj.PozId = model.PozId;
                existingPozMetraj.IsGrubuId = userSelectedIsGrubuId;
                existingPozMetraj.PozNo = model.PozNo?.Trim() ?? "";
                existingPozMetraj.ImalatinCinsi = model.ImalatinCinsi?.Trim() ?? "";
                existingPozMetraj.EnumBirim = model.EnumBirim;
                existingPozMetraj.Miktar = model.Miktar;
                existingPozMetraj.BirimFiyat = model.BirimFiyat;
                existingPozMetraj.IsElleGiris = model.IsElleGiris;
                existingPozMetraj.Mahal = model.Mahal?.Trim() ?? "";
                existingPozMetraj.GuncellemeTarih = DateTime.Now;

                // Update Satinalma fields
                existingPozMetraj.SatinalmaIscilik = model.SatinalmaIscilik;
                existingPozMetraj.SatinalmaNakliye = model.SatinalmaNakliye;
                existingPozMetraj.SatinalmaMontaj = model.SatinalmaMontaj;
                existingPozMetraj.SatinalmaToplamFiyat = model.SatinalmaToplamFiyat;

                // Update Teknik Ofis fields
                existingPozMetraj.IscilikNakliyeMontaj = model.IscilikNakliyeMontaj;
                existingPozMetraj.Malzeme = model.Malzeme;

                existingPozMetraj.TalepId = model.TalepId;
                existingPozMetraj.IsSatinalmaGonderildi = model.IsSatinalmaGonderildi;

                decimal selectedPrice = (model.SecilenFiyat.HasValue && model.SecilenFiyat.Value > 0)
                    ? model.SecilenFiyat.Value
                    : (model.BirimFiyat > 0 ? model.BirimFiyat : 1m);

                existingPozMetraj.SecilenFiyat = selectedPrice;

                // Apply cost calculation logic with contractor profit on HAM MALIYET
                CalculatePozMetrajCosts(existingPozMetraj, muteahhitKarOrani);

                Console.WriteLine($"Updating PozMetraj ID: {model.Id} with Type: {model.EnumPozMetrajTuru}");

                bool result = await _pozMetrajWriteRepository.UpdateAsync(existingPozMetraj);

                if (!result)
                {
                    return (false, "Update operation failed");
                }

                await _pozMetrajWriteRepository.SaveAsync();

                // Notify appropriate parent for total recalculation
                if (model.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet && model.YaklasikMaliyetId.HasValue)
                {
                    await NotifyYaklasikMaliyetTotalChangeAsync(model.YaklasikMaliyetId.Value, cancellationToken);
                }
                else if (model.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme && model.AltYukleniciSozlesmeId.HasValue)
                {
                    await NotifyAltYukleniciSozlesmeTotalChangeAsync(model.AltYukleniciSozlesmeId.Value, cancellationToken);
                }

                Console.WriteLine($"PozMetraj updated successfully with Type: {existingPozMetraj.EnumPozMetrajTuru}");
                return (true, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating PozMetraj: {ex.Message}");
                return (false, $"Exception occurred: {ex.Message}");
            }
        }

        public async Task<bool> DeletePozMetrajAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var pozMetraj = await _pozMetrajReadRepository.GetWhere(p => p.Id == id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (pozMetraj == null)
                    return false;

                // Store parent info for notification
                var enumPozMetrajTuru = pozMetraj.EnumPozMetrajTuru;
                var yaklasikMaliyetId = pozMetraj.YaklasikMaliyetId;
                var altYukleniciSozlesmeId = pozMetraj.AltYukleniciSozlesmeId;

                pozMetraj.Durum = CommonStatus.Deactive;
                pozMetraj.GuncellemeTarih = DateTime.Now;

                bool result = await _pozMetrajWriteRepository.UpdateAsync(pozMetraj);

                if (result)
                {
                    await _pozMetrajWriteRepository.SaveAsync();

                    // Notify appropriate parent for total recalculation
                    if (enumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet && yaklasikMaliyetId.HasValue)
                    {
                        await NotifyYaklasikMaliyetTotalChangeAsync(yaklasikMaliyetId.Value, cancellationToken);
                    }
                    else if (enumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme && altYukleniciSozlesmeId.HasValue)
                    {
                        await NotifyAltYukleniciSozlesmeTotalChangeAsync(altYukleniciSozlesmeId.Value, cancellationToken);
                    }
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        // Method to copy YaklasikMaliyet to HamMaliyet
        public async Task<CopyYaklasikMaliyetToHamMaliyetResponse> CopyYaklasikMaliyetToHamMaliyetAsync(List<long> pozMetrajIds, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine($"Starting copy operation for {pozMetrajIds.Count} PozMetraj items");

                if (pozMetrajIds == null || !pozMetrajIds.Any())
                {
                    return new CopyYaklasikMaliyetToHamMaliyetResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "No PozMetraj IDs provided"
                    };
                }

                var pozMetrajlar = await _pozMetrajReadRepository
                    .GetWhere(p => pozMetrajIds.Contains(p.Id) && p.Durum == CommonStatus.Active)
                    .Include(p => p.IsGrubu)
                    .Include(p => p.YaklasikMaliyet)
                    .Include(p => p.AltYukleniciSozlesme)
                    .ToListAsync(cancellationToken);

                if (!pozMetrajlar.Any())
                {
                    return new CopyYaklasikMaliyetToHamMaliyetResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "No active PozMetraj found with provided IDs"
                    };
                }

                int updatedCount = 0;
                var updatedPozMetrajlar = new List<PozMetrajVM>();
                var yaklasikMaliyetIds = new HashSet<long>();
                var altYukleniciSozlesmeIds = new HashSet<long>();

                foreach (var pozMetraj in pozMetrajlar)
                {
                    // Copy YaklasikMaliyet values to HamMaliyet
                    // The logic is: set IscilikNakliyeMontaj + Malzeme = BirimFiyat
                    // So that HamMaliyet calculation (miktar * (IscilikNakliyeMontaj + Malzeme)) = YaklasikMaliyet
                    var birimFiyat = pozMetraj.SecilenFiyat ?? pozMetraj.BirimFiyat;

                    // Split the birimFiyat equally between IscilikNakliyeMontaj and Malzeme
                    // You can adjust this logic based on business requirements
                    pozMetraj.IscilikNakliyeMontaj = birimFiyat * 0.6m; // 60% for labor/transport/assembly
                    pozMetraj.Malzeme = birimFiyat * 0.4m; // 40% for materials

                    pozMetraj.GuncellemeTarih = DateTime.Now;

                    decimal muteahhitKarOrani = 0;

                    // Get contractor profit rate based on type
                    if (pozMetraj.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet && pozMetraj.YaklasikMaliyetId.HasValue)
                    {
                        var yaklasikMaliyet = await _yaklasikMaliyetReadRepository
                            .GetWhere(y => y.Id == pozMetraj.YaklasikMaliyetId.Value)
                            .Select(y => new { y.MuteahhitKarOrani })
                            .FirstOrDefaultAsync(cancellationToken);

                        muteahhitKarOrani = yaklasikMaliyet?.MuteahhitKarOrani ?? 25.0m;
                        yaklasikMaliyetIds.Add(pozMetraj.YaklasikMaliyetId.Value);
                    }
                    else if (pozMetraj.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme && pozMetraj.AltYukleniciSozlesmeId.HasValue)
                    {
                        // No contractor profit for AltYukleniciSozlesme
                        muteahhitKarOrani = 0;
                        altYukleniciSozlesmeIds.Add(pozMetraj.AltYukleniciSozlesmeId.Value);
                    }

                    // Recalculate costs with new HamMaliyet values
                    CalculatePozMetrajCosts(pozMetraj, muteahhitKarOrani);

                    await _pozMetrajWriteRepository.UpdateAsync(pozMetraj);
                    updatedCount++;

                    // Map to VM for response
                    var pozMetrajVM = _mapper.Map<PozMetrajVM>(pozMetraj);
                    updatedPozMetrajlar.Add(pozMetrajVM);

                    Console.WriteLine($"Copied YaklasikMaliyet to HamMaliyet for PozMetraj ID: {pozMetraj.Id} (Type: {pozMetraj.EnumPozMetrajTuru})");
                    Console.WriteLine($"  BirimFiyat: {birimFiyat:C}");
                    Console.WriteLine($"  New IscilikNakliyeMontaj: {pozMetraj.IscilikNakliyeMontaj:C}");
                    Console.WriteLine($"  New Malzeme: {pozMetraj.Malzeme:C}");
                    Console.WriteLine($"  ToplamYaklasikMaliyet: {pozMetraj.ToplamYaklasikMaliyet:C}");
                    Console.WriteLine($"  ToplamHamMaliyet: {pozMetraj.ToplamHamMaliyet:C}");
                    Console.WriteLine($"  ToplamHamMaliyetWithKar: {pozMetraj.ToplamHamMaliyetWithKar:C}");
                }

                await _pozMetrajWriteRepository.SaveAsync();

                // Notify parent records for total recalculation
                foreach (var yaklasikMaliyetId in yaklasikMaliyetIds)
                {
                    await NotifyYaklasikMaliyetTotalChangeAsync(yaklasikMaliyetId, cancellationToken);
                }

                foreach (var altYukleniciSozlesmeId in altYukleniciSozlesmeIds)
                {
                    await NotifyAltYukleniciSozlesmeTotalChangeAsync(altYukleniciSozlesmeId, cancellationToken);
                }

                Console.WriteLine($"Successfully copied YaklasikMaliyet to HamMaliyet for {updatedCount} PozMetraj items");

                return new CopyYaklasikMaliyetToHamMaliyetResponse
                {
                    IsSuccess = true,
                    UpdatedCount = updatedCount,
                    UpdatedPozMetrajlar = updatedPozMetrajlar
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error copying YaklasikMaliyet to HamMaliyet: {ex.Message}");
                return new CopyYaklasikMaliyetToHamMaliyetResponse
                {
                    IsSuccess = false,
                    ErrorMessage = $"Error during copy operation: {ex.Message}"
                };
            }
        }

        public async Task<List<PozMetrajSatinalmaVM>> SendToSatinalmaAsync(List<long> pozMetrajIds, CancellationToken cancellationToken)
        {
            try
            {
                var pozMetrajList = new List<PozMetrajSatinalmaVM>();

                if (pozMetrajIds == null || !pozMetrajIds.Any() || pozMetrajIds.All(id => id <= 0))
                    return pozMetrajList;

                var pozMetrajs = await _pozMetrajReadRepository
                    .GetWhere(p => pozMetrajIds.Contains(p.Id) && p.Durum == CommonStatus.Active)
                    .Include(p => p.YaklasikMaliyet)
                        .ThenInclude(y => y.Proje)
                    .Include(p => p.AltYukleniciSozlesme)
                        .ThenInclude(a => a.Sozlesme)
                            .ThenInclude(s => s.Proje)
                    .Include(p => p.Poz)
                    .Include(p => p.IsGrubu)
                    .ToListAsync(cancellationToken);

                if (!pozMetrajs.Any())
                    return pozMetrajList;

                // NEW: Handle both types - group by parent type and ID
                var groupedByParent = pozMetrajs.GroupBy(p => new { p.EnumPozMetrajTuru, ParentId = p.GetParentId() });

                foreach (var group in groupedByParent)
                {
                    Proje proje = null;
                    string parentName = "";

                    if (group.Key.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet)
                    {
                        var yaklasikMaliyet = group.First().YaklasikMaliyet;
                        if (yaklasikMaliyet?.Proje == null) continue;
                        proje = yaklasikMaliyet.Proje;
                        parentName = yaklasikMaliyet.Ad;
                    }
                    else if (group.Key.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme)
                    {
                        var altYukleniciSozlesme = group.First().AltYukleniciSozlesme;
                        if (altYukleniciSozlesme?.Sozlesme?.Proje == null) continue;
                        proje = altYukleniciSozlesme.Sozlesme.Proje;
                        parentName = altYukleniciSozlesme.SozlesmeNumarasi;
                    }

                    if (proje == null) continue;

                    var talep = new Talep
                    {
                        SantiyeId = proje.SantiyeId ?? 0,
                        No = $"TLP-{group.Key.EnumPozMetrajTuru}-{DateTime.Now:yyyyMMdd}-{group.Key.ParentId}",
                        Ad = $"{group.Key.EnumPozMetrajTuru} Fiyat Talebi - {parentName}",
                        Aciklama = $"{group.Key.EnumPozMetrajTuru} hesaplaması için fiyat talebi",
                        Tarih = DateTime.Now,
                        SonTarih = DateTime.Now.AddDays(7),
                        EnumTalepDurum = EnumTalepDurum.Talep,
                        EnumTalepTip = EnumTalepTip.TLP,
                        Durum = CommonStatus.Active,
                        EklemeTarih = DateTime.Now
                    };

                    (bool talepResult, Talep talepEntity) = await _talepWriteRepository.InsertAsync(talep, cancellationToken);

                    if (!talepResult || talepEntity == null)
                        continue;

                    await _talepWriteRepository.SaveAsync();

                    foreach (var pozMetraj in group)
                    {
                        pozMetraj.TalepId = talepEntity.Id;
                        pozMetraj.IsSatinalmaGonderildi = true;
                        pozMetraj.GuncellemeTarih = DateTime.Now;

                        await _pozMetrajWriteRepository.UpdateAsync(pozMetraj);

                        var talepMalzeme = new TalepMalzeme
                        {
                            TalepId = talepEntity.Id,
                            MalzemeId = 0,
                            Ad = pozMetraj.ImalatinCinsi ?? "",
                            Kod = pozMetraj.PozNo ?? "",
                            Aciklama = pozMetraj.Mahal ?? "",
                            Miktar = (double)pozMetraj.Miktar,
                            EnumBirim = pozMetraj.EnumBirim,
                            EnumMalzemeDurum = EnumMalzemeDurum.Bekliyor,
                            Durum = CommonStatus.Active,
                            EklemeTarih = DateTime.Now
                        };

                        (bool talepMalzemeResult, TalepMalzeme talepMalzemeEntity) =
                            await _talepMalzemeWriteRepository.InsertAsync(talepMalzeme, cancellationToken);

                        if (talepMalzemeResult && talepMalzemeEntity != null)
                        {
                            await _talepMalzemeWriteRepository.SaveAsync();

                            pozMetrajList.Add(new PozMetrajSatinalmaVM
                            {
                                PozMetrajId = pozMetraj.Id,
                                EnumPozMetrajTuru = pozMetraj.EnumPozMetrajTuru,
                                EnumPozMetrajTuruAd = pozMetraj.EnumPozMetrajTuru.ToString(),
                                PozNo = pozMetraj.PozNo ?? "",
                                ImalatinCinsi = pozMetraj.ImalatinCinsi ?? "",
                                Mahal = pozMetraj.Mahal ?? "",
                                IsGrubuId = pozMetraj.IsGrubuId,
                                IsGrubuAd = pozMetraj.IsGrubu?.Ad ?? "",
                                EnumBirim = pozMetraj.EnumBirim,
                                EnumBirimAd = pozMetraj.EnumBirim.ToString(),
                                Miktar = pozMetraj.Miktar,
                                BirimFiyat = pozMetraj.BirimFiyat,
                                TalepId = talepEntity.Id,
                                IscilikNakliyeMontaj = pozMetraj.IscilikNakliyeMontaj,
                                Malzeme = pozMetraj.Malzeme
                            });
                        }
                    }
                }

                await _pozMetrajWriteRepository.SaveAsync();
                return pozMetrajList;
            }
            catch
            {
                return new List<PozMetrajSatinalmaVM>();
            }
        }

        public async Task<bool> UpdatePozMetrajPricesFromSatinalmaAsync(long talepId, CancellationToken cancellationToken)
        {
            try
            {
                var talep = await _talepReadRepository.GetWhere(t => t.Id == talepId)
                    .Include(t => t.TalepMalzemes)
                    .ThenInclude(tm => tm.TalepMalzemeDetays)
                    .FirstOrDefaultAsync(cancellationToken);

                if (talep == null)
                    return false;

                var pozMetrajs = await _pozMetrajReadRepository
                    .GetWhere(p => p.TalepId == talepId && p.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                if (!pozMetrajs.Any())
                    return false;

                bool updatedAny = false;
                var yaklasikMaliyetIds = new HashSet<long>();
                var altYukleniciSozlesmeIds = new HashSet<long>();

                foreach (var pozMetraj in pozMetrajs)
                {
                    var talepMalzeme = talep.TalepMalzemes?.FirstOrDefault(tm =>
                        tm.Kod == pozMetraj.PozNo &&
                        tm.Ad == pozMetraj.ImalatinCinsi &&
                        tm.Durum == CommonStatus.Active);

                    if (talepMalzeme == null)
                        continue;

                    var bestOffer = talepMalzeme.TalepMalzemeDetays?
                        .Where(tmd => tmd != null && tmd.Durum == CommonStatus.Active)
                        .OrderBy(tmd => tmd.BirimFiyat)
                        .FirstOrDefault();

                    if (bestOffer == null)
                        continue;

                    pozMetraj.SatinalmaIscilik = (decimal)(bestOffer.BirimFiyat * 0.3);
                    pozMetraj.SatinalmaNakliye = (decimal)(bestOffer.BirimFiyat * 0.1);
                    pozMetraj.SatinalmaMontaj = (decimal)(bestOffer.BirimFiyat * 0.1);
                    pozMetraj.SatinalmaToplamFiyat = (decimal)bestOffer.BirimFiyat;
                    pozMetraj.GuncellemeTarih = DateTime.Now;

                    await _pozMetrajWriteRepository.UpdateAsync(pozMetraj);
                    updatedAny = true;

                    // Collect parent IDs for notification
                    if (pozMetraj.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet && pozMetraj.YaklasikMaliyetId.HasValue)
                    {
                        yaklasikMaliyetIds.Add(pozMetraj.YaklasikMaliyetId.Value);
                    }
                    else if (pozMetraj.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme && pozMetraj.AltYukleniciSozlesmeId.HasValue)
                    {
                        altYukleniciSozlesmeIds.Add(pozMetraj.AltYukleniciSozlesmeId.Value);
                    }
                }

                if (updatedAny)
                {
                    await _pozMetrajWriteRepository.SaveAsync();

                    // Notify parent records for total recalculation
                    foreach (var yaklasikMaliyetId in yaklasikMaliyetIds)
                    {
                        await NotifyYaklasikMaliyetTotalChangeAsync(yaklasikMaliyetId, cancellationToken);
                    }

                    foreach (var altYukleniciSozlesmeId in altYukleniciSozlesmeIds)
                    {
                        await NotifyAltYukleniciSozlesmeTotalChangeAsync(altYukleniciSozlesmeId, cancellationToken);
                    }
                }

                return updatedAny;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<PozMetraj>> GetPozMetrajsByIsGrubuAsync(long? yaklasikMaliyetId, long? altYukleniciSozlesmeId, long isGrubuId, bool includeChildren, CancellationToken cancellationToken)
        {
            try
            {
                var baseQuery = _pozMetrajReadRepository.GetAll(false)
                    .Where(p => p.Durum == CommonStatus.Active);

                // NEW: Filter by parent based on provided IDs
                if (yaklasikMaliyetId.HasValue && yaklasikMaliyetId.Value > 0)
                {
                    baseQuery = baseQuery.Where(p => p.YaklasikMaliyetId == yaklasikMaliyetId.Value);
                }
                else if (altYukleniciSozlesmeId.HasValue && altYukleniciSozlesmeId.Value > 0)
                {
                    baseQuery = baseQuery.Where(p => p.AltYukleniciSozlesmeId == altYukleniciSozlesmeId.Value);
                }
                else
                {
                    return new List<PozMetraj>(); // Must specify at least one parent
                }

                if (includeChildren)
                {
                    var allChildren = await _isGrubuService.GetAllChildrenRecursiveAsync(isGrubuId, cancellationToken);
                    var allIds = allChildren.Select(x => x.Id).ToList();
                    allIds.Add(isGrubuId);

                    baseQuery = baseQuery.Where(p => p.IsGrubuId.HasValue && allIds.Contains(p.IsGrubuId.Value));
                }
                else
                {
                    baseQuery = baseQuery.Where(p => p.IsGrubuId == isGrubuId);
                }

                return await baseQuery
                    .Include(p => p.Poz)
                    .Include(p => p.IsGrubu)
                    .Include(p => p.YaklasikMaliyet)
                    .Include(p => p.AltYukleniciSozlesme)
                    .OrderBy(p => p.IsGrubu != null ? p.IsGrubu.FullPath : "")
                    .ThenBy(p => p.PozNo)
                    .ThenBy(p => p.Mahal)
                    .ToListAsync(cancellationToken);
            }
            catch
            {
                return new List<PozMetraj>();
            }
        }

        public async Task<bool> BulkUpdatePozMetrajIsGrubuAsync(List<long> pozMetrajIds, long? isGrubuId, CancellationToken cancellationToken)
        {
            try
            {
                if (isGrubuId.HasValue)
                {
                    var isGrubu = await _isGrubuReadRepository
                        .GetWhere(ig => ig.Id == isGrubuId.Value && ig.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (isGrubu == null)
                        return false;
                }

                var pozMetrajlar = await _pozMetrajReadRepository
                    .GetWhere(p => pozMetrajIds.Contains(p.Id) && p.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                if (!pozMetrajlar.Any())
                    return false;

                var yaklasikMaliyetIds = new HashSet<long>();
                var altYukleniciSozlesmeIds = new HashSet<long>();

                foreach (var pozMetraj in pozMetrajlar)
                {
                    pozMetraj.IsGrubuId = isGrubuId;
                    pozMetraj.GuncellemeTarih = DateTime.Now;
                    await _pozMetrajWriteRepository.UpdateAsync(pozMetraj);

                    // Collect parent IDs for notification
                    if (pozMetraj.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet && pozMetraj.YaklasikMaliyetId.HasValue)
                    {
                        yaklasikMaliyetIds.Add(pozMetraj.YaklasikMaliyetId.Value);
                    }
                    else if (pozMetraj.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme && pozMetraj.AltYukleniciSozlesmeId.HasValue)
                    {
                        altYukleniciSozlesmeIds.Add(pozMetraj.AltYukleniciSozlesmeId.Value);
                    }
                }

                await _pozMetrajWriteRepository.SaveAsync();

                // Notify parent records for total recalculation
                foreach (var yaklasikMaliyetId in yaklasikMaliyetIds)
                {
                    await NotifyYaklasikMaliyetTotalChangeAsync(yaklasikMaliyetId, cancellationToken);
                }

                foreach (var altYukleniciSozlesmeId in altYukleniciSozlesmeIds)
                {
                    await NotifyAltYukleniciSozlesmeTotalChangeAsync(altYukleniciSozlesmeId, cancellationToken);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        // UPDATED: GetIsGrubuMaliyetOzetAsync - Use HamMaliyetWithKar for calculations
        public async Task<List<IsGrubuMaliyetOzetVM>> GetIsGrubuMaliyetOzetAsync(long? yaklasikMaliyetId, long? altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            try
            {
                // Start with base query
                var baseQuery = _pozMetrajReadRepository
                    .GetWhere(p => p.Durum == CommonStatus.Active && p.IsGrubuId.HasValue);

                // Apply parent filtering first, then include
                if (yaklasikMaliyetId.HasValue && yaklasikMaliyetId.Value > 0)
                {
                    baseQuery = baseQuery.Where(p => p.YaklasikMaliyetId == yaklasikMaliyetId.Value);
                }
                else if (altYukleniciSozlesmeId.HasValue && altYukleniciSozlesmeId.Value > 0)
                {
                    baseQuery = baseQuery.Where(p => p.AltYukleniciSozlesmeId == altYukleniciSozlesmeId.Value);
                }
                else
                {
                    return new List<IsGrubuMaliyetOzetVM>(); // Must specify at least one parent
                }

                // Apply Include at the end
                var pozMetrajsWithIsGrubu = await baseQuery
                    .Include(p => p.IsGrubu)
                    .ToListAsync(cancellationToken);

                // Use appropriate cost field for IsGrubu calculations
                // We'll use the larger of the two values for display purposes
                var totalMaliyet = pozMetrajsWithIsGrubu.Sum(p => Math.Max(
                    p.ToplamYaklasikMaliyet ?? 0,
                    p.ToplamHamMaliyetWithKar ?? 0
                ));

                var isGrubuGroups = pozMetrajsWithIsGrubu
                    .GroupBy(p => new { p.IsGrubuId, p.IsGrubu.Ad, p.IsGrubu.FullPath })
                    .Select(g => new IsGrubuMaliyetOzetVM
                    {
                        IsGrubuId = g.Key.IsGrubuId ?? 0,
                        IsGrubuAd = g.Key.Ad ?? "",
                        IsGrubuFullPath = g.Key.FullPath ?? "",
                        PozSayisi = g.Count(),
                        ToplamMaliyet = g.Sum(p => Math.Max(
                            p.ToplamYaklasikMaliyet ?? 0,
                            p.ToplamHamMaliyetWithKar ?? 0
                        )),
                        Yuzde = totalMaliyet > 0 ? (g.Sum(p => Math.Max(
                            p.ToplamYaklasikMaliyet ?? 0,
                            p.ToplamHamMaliyetWithKar ?? 0
                        )) / totalMaliyet) * 100 : 0
                    })
                    .OrderBy(x => x.IsGrubuFullPath)
                    .ToList();

                return isGrubuGroups;
            }
            catch
            {
                return new List<IsGrubuMaliyetOzetVM>();
            }
        }

        // UPDATED: GetIsGrubuPursantajAsync - Use HamMaliyetWithKar for calculations
        public async Task<List<IsGrubuPursantajVM>> GetIsGrubuPursantajAsync(long? yaklasikMaliyetId, long? altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            try
            {
                // Start with base query
                var baseQuery = _pozMetrajReadRepository
                    .GetWhere(p => p.Durum == CommonStatus.Active && p.IsGrubuId.HasValue);

                // Apply parent filtering first, then include
                if (yaklasikMaliyetId.HasValue && yaklasikMaliyetId.Value > 0)
                {
                    baseQuery = baseQuery.Where(p => p.YaklasikMaliyetId == yaklasikMaliyetId.Value);
                }
                else if (altYukleniciSozlesmeId.HasValue && altYukleniciSozlesmeId.Value > 0)
                {
                    baseQuery = baseQuery.Where(p => p.AltYukleniciSozlesmeId == altYukleniciSozlesmeId.Value);
                }
                else
                {
                    return new List<IsGrubuPursantajVM>(); // Must specify at least one parent
                }

                // Apply Include at the end
                var pozMetrajsWithIsGrubu = await baseQuery
                    .Include(p => p.IsGrubu)
                    .ToListAsync(cancellationToken);

                // Use appropriate cost field for pursantaj calculations
                var totalMaliyet = pozMetrajsWithIsGrubu.Sum(p => Math.Max(
                    p.ToplamYaklasikMaliyet ?? 0,
                    p.ToplamHamMaliyetWithKar ?? 0
                ));

                var isGrubuPursantajlar = pozMetrajsWithIsGrubu
                    .GroupBy(p => new { p.IsGrubuId, p.IsGrubu.Ad, p.IsGrubu.FullPath })
                    .Select(g => new IsGrubuPursantajVM
                    {
                        IsGrubuId = g.Key.IsGrubuId ?? 0,
                        IsGrubuAd = g.Key.Ad ?? "",
                        IsGrubuFullPath = g.Key.FullPath ?? "",
                        Tutar = g.Sum(p => Math.Max(
                            p.ToplamYaklasikMaliyet ?? 0,
                            p.ToplamHamMaliyetWithKar ?? 0
                        )),
                        Yuzde = totalMaliyet > 0 ? (g.Sum(p => Math.Max(
                            p.ToplamYaklasikMaliyet ?? 0,
                            p.ToplamHamMaliyetWithKar ?? 0
                        )) / totalMaliyet) * 100 : 0
                    })
                    .OrderBy(x => x.IsGrubuFullPath)
                    .ToList();

                return isGrubuPursantajlar;
            }
            catch
            {
                return new List<IsGrubuPursantajVM>();
            }
        }

        public async Task<PozMetrajExcelImportResponse> ImportPozMetrajFromExcelAsync(PozMetrajExcelImportRequest request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.ExcelFile == null || request.ExcelFile.Length == 0)
                {
                    return new PozMetrajExcelImportResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Excel dosyası boş veya geçersiz"
                    };
                }

                // NEW: Validate parent configuration based on type
                if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet)
                {
                    if (!request.YaklasikMaliyetId.HasValue || request.YaklasikMaliyetId.Value <= 0)
                    {
                        return new PozMetrajExcelImportResponse
                        {
                            IsSuccess = false,
                            ErrorMessage = "YaklasikMaliyet türü için YaklasikMaliyetId gereklidir"
                        };
                    }

                    // Validate YaklasikMaliyet exists
                    var yaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == request.YaklasikMaliyetId.Value && y.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (yaklasikMaliyet == null)
                    {
                        return new PozMetrajExcelImportResponse
                        {
                            IsSuccess = false,
                            ErrorMessage = "Yaklaşık maliyet bulunamadı"
                        };
                    }
                }
                else if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme)
                {
                    if (!request.AltYukleniciSozlesmeId.HasValue || request.AltYukleniciSozlesmeId.Value <= 0)
                    {
                        return new PozMetrajExcelImportResponse
                        {
                            IsSuccess = false,
                            ErrorMessage = "AltYukleniciSozlesme türü için AltYukleniciSozlesmeId gereklidir"
                        };
                    }

                    // Validate AltYukleniciSozlesme exists
                    var altYukleniciSozlesme = await _altYukleniciSozlesmeReadRepository.GetWhere(a => a.Id == request.AltYukleniciSozlesmeId.Value && a.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (altYukleniciSozlesme == null)
                    {
                        return new PozMetrajExcelImportResponse
                        {
                            IsSuccess = false,
                            ErrorMessage = "Alt yüklenici sözleşmesi bulunamadı"
                        };
                    }
                }

                // Validate IsGrubu exists
                var isGrubu = await _isGrubuReadRepository.GetWhere(ig => ig.Id == request.IsGrubuId && ig.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (isGrubu == null)
                {
                    return new PozMetrajExcelImportResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "İş grubu bulunamadı"
                    };
                }

                var results = new List<PozMetrajImportResult>();
                var generalErrors = new List<string>();

                using (var stream = new MemoryStream())
                {
                    await request.ExcelFile.CopyToAsync(stream, cancellationToken);
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        var rowCount = worksheet.Dimension?.Rows ?? 0;

                        if (rowCount <= 1)
                        {
                            return new PozMetrajExcelImportResponse
                            {
                                IsSuccess = false,
                                ErrorMessage = "Excel dosyasında veri bulunamadı"
                            };
                        }

                        var successCount = 0;
                        var errorCount = 0;

                        // Get contractor profit rate if YaklasikMaliyet type
                        decimal muteahhitKarOrani = 0;
                        if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet && request.YaklasikMaliyetId.HasValue)
                        {
                            var yaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == request.YaklasikMaliyetId.Value)
                                .Select(y => new { y.MuteahhitKarOrani })
                                .FirstOrDefaultAsync(cancellationToken);
                            muteahhitKarOrani = yaklasikMaliyet?.MuteahhitKarOrani ?? 25.0m;
                        }

                        // Process rows starting from row 2 (skip header)
                        for (int row = 2; row <= rowCount; row++)
                        {
                            var importResult = new PozMetrajImportResult { RowNumber = row };

                            try
                            {
                                // Read Excel data
                                var pozNo = worksheet.Cells[row, 1].Text?.Trim() ?? "";
                                var imalatinCinsi = worksheet.Cells[row, 2].Text?.Trim() ?? "";
                                var birimStr = worksheet.Cells[row, 3].Text?.Trim() ?? "";
                                var miktarStr = worksheet.Cells[row, 4].Text?.Trim() ?? "0";
                                var birimFiyatStr = worksheet.Cells[row, 5].Text?.Trim() ?? "0";
                                var mahal = worksheet.Cells[row, 6].Text?.Trim() ?? "";
                                var iscilikStr = worksheet.Cells[row, 7].Text?.Trim() ?? "";
                                var malzemeStr = worksheet.Cells[row, 8].Text?.Trim() ?? "";

                                var validationErrors = new List<string>();

                                // Validate required fields
                                if (string.IsNullOrEmpty(pozNo))
                                    validationErrors.Add("Poz No boş olamaz");

                                if (string.IsNullOrEmpty(imalatinCinsi))
                                    validationErrors.Add("İmalatın Cinsi boş olamaz");

                                // Parse EnumBirim
                                if (!Enum.TryParse<EnumBirim>(birimStr, true, out var enumBirim))
                                {
                                    validationErrors.Add($"Geçersiz birim: {birimStr}");
                                }

                                // Parse numeric values
                                if (!decimal.TryParse(miktarStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var miktar) || miktar <= 0)
                                {
                                    validationErrors.Add($"Geçersiz miktar: {miktarStr}");
                                }

                                if (!decimal.TryParse(birimFiyatStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var birimFiyat) || birimFiyat < 0)
                                {
                                    validationErrors.Add($"Geçersiz birim fiyat: {birimFiyatStr}");
                                }

                                decimal? iscilik = null;
                                if (!string.IsNullOrEmpty(iscilikStr) &&
                                    decimal.TryParse(iscilikStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var iscilikValue))
                                {
                                    iscilik = iscilikValue;
                                }

                                decimal? malzeme = null;
                                if (!string.IsNullOrEmpty(malzemeStr) &&
                                    decimal.TryParse(malzemeStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var malzemeValue))
                                {
                                    malzeme = malzemeValue;
                                }

                                if (validationErrors.Any())
                                {
                                    importResult.IsSuccess = false;
                                    importResult.ValidationErrors = validationErrors;
                                    importResult.ErrorMessage = string.Join(", ", validationErrors);
                                    results.Add(importResult);
                                    errorCount++;
                                    continue;
                                }

                                // Create PozMetraj with correct type configuration
                                var pozMetraj = new PozMetraj
                                {
                                    EnumPozMetrajTuru = request.EnumPozMetrajTuru,
                                    YaklasikMaliyetId = request.YaklasikMaliyetId,
                                    AltYukleniciSozlesmeId = request.AltYukleniciSozlesmeId,
                                    IsGrubuId = request.IsGrubuId,
                                    PozNo = pozNo,
                                    ImalatinCinsi = imalatinCinsi,
                                    EnumBirim = enumBirim,
                                    Miktar = miktar,
                                    BirimFiyat = birimFiyat,
                                    Mahal = mahal,
                                    IsElleGiris = true,
                                    IscilikNakliyeMontaj = iscilik,
                                    Malzeme = malzeme,
                                    Durum = CommonStatus.Active,
                                    EklemeTarih = DateTime.Now
                                };

                                pozMetraj.SecilenFiyat = birimFiyat > 0 ? birimFiyat : 1m;

                                // Calculate costs with contractor profit on HAM MALIYET
                                CalculatePozMetrajCosts(pozMetraj, muteahhitKarOrani);

                                var (createResult, createdEntity) = await _pozMetrajWriteRepository.InsertAsync(pozMetraj, cancellationToken);

                                if (createResult && createdEntity != null)
                                {
                                    importResult.IsSuccess = true;
                                    importResult.PozMetrajId = createdEntity.Id;
                                    importResult.PozNo = pozNo;
                                    importResult.ImalatinCinsi = imalatinCinsi;
                                    successCount++;
                                }
                                else
                                {
                                    importResult.IsSuccess = false;
                                    importResult.ErrorMessage = "Veritabanına kayıt sırasında hata";
                                    errorCount++;
                                }

                                results.Add(importResult);
                            }
                            catch (Exception ex)
                            {
                                importResult.IsSuccess = false;
                                importResult.ErrorMessage = $"Satır işleme hatası: {ex.Message}";
                                results.Add(importResult);
                                errorCount++;
                            }
                        }

                        if (successCount > 0)
                        {
                            await _pozMetrajWriteRepository.SaveAsync();

                            // Notify appropriate parent for total recalculation
                            if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet && request.YaklasikMaliyetId.HasValue)
                            {
                                await NotifyYaklasikMaliyetTotalChangeAsync(request.YaklasikMaliyetId.Value, cancellationToken);
                            }
                            else if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme && request.AltYukleniciSozlesmeId.HasValue)
                            {
                                await NotifyAltYukleniciSozlesmeTotalChangeAsync(request.AltYukleniciSozlesmeId.Value, cancellationToken);
                            }
                        }

                        return new PozMetrajExcelImportResponse
                        {
                            IsSuccess = successCount > 0,
                            TotalRows = rowCount - 1, // Exclude header
                            SuccessCount = successCount,
                            ErrorCount = errorCount,
                            Results = results,
                            GeneralErrors = generalErrors
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return new PozMetrajExcelImportResponse
                {
                    IsSuccess = false,
                    ErrorMessage = $"Excel import hatası: {ex.Message}"
                };
            }
        }

        public async Task<ExcelTemplateResponse> GeneratePozMetrajTemplateAsync()
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("PozMetraj Template");

                    // Add headers
                    worksheet.Cells[1, 1].Value = "Poz No";
                    worksheet.Cells[1, 2].Value = "İmalatın Cinsi";
                    worksheet.Cells[1, 3].Value = "Birim";
                    worksheet.Cells[1, 4].Value = "Miktar";
                    worksheet.Cells[1, 5].Value = "Birim Fiyat";
                    worksheet.Cells[1, 6].Value = "Mahal";
                    worksheet.Cells[1, 7].Value = "İşcilik/Nakliye/Montaj";
                    worksheet.Cells[1, 8].Value = "Malzeme";

                    // Format headers
                    using (var range = worksheet.Cells[1, 1, 1, 8])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    }

                    // Add sample data
                    worksheet.Cells[2, 1].Value = "01.001";
                    worksheet.Cells[2, 2].Value = "Örnek İmalat Cinsi";
                    worksheet.Cells[2, 3].Value = "m3";
                    worksheet.Cells[2, 4].Value = 100;
                    worksheet.Cells[2, 5].Value = 150.50;
                    worksheet.Cells[2, 6].Value = "Zemin Kat";
                    worksheet.Cells[2, 7].Value = 90.30;
                    worksheet.Cells[2, 8].Value = 60.20;

                    // Auto-fit columns
                    worksheet.Cells.AutoFitColumns();

                    // Data validation for Birim column using AddListValidation method
                    var birimValues = Enum.GetNames(typeof(EnumBirim));
                    var validation = worksheet.DataValidations.AddListValidation("C:C");
                    validation.ShowErrorMessage = true;
                    validation.ErrorTitle = "Geçersiz Birim";
                    validation.Error = "Lütfen listeden geçerli bir birim seçin.";

                    foreach (var birim in birimValues)
                    {
                        validation.Formula.Values.Add(birim);
                    }

                    var fileContent = package.GetAsByteArray();

                    return new ExcelTemplateResponse
                    {
                        FileContent = fileContent,
                        FileName = "PozMetraj_Template.xlsx",
                        ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                    };
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Template oluşturulamadı: {ex.Message}");
            }
        }

        // UPDATED: Cost summary with separate costs
        public async Task<TeknikOfisCostSummaryVM> GetTeknikOfisCostSummaryAsync(long? yaklasikMaliyetId, long? altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            try
            {
                var filterModel = new PozMetrajFilterModel
                {
                    YaklasikMaliyetId = yaklasikMaliyetId,
                    AltYukleniciSozlesmeId = altYukleniciSozlesmeId
                };

                var pozMetrajlar = await GetPozMetrajsAsync(filterModel, cancellationToken);

                // Separate calculations for YaklasikMaliyet and HamMaliyet
                var teknikOfisSummary = new TeknikOfisCostSummaryVM
                {
                    ToplamIscilikNakliyeMontaj = pozMetrajlar.Sum(p => p.IscilikNakliyeMontaj ?? 0),
                    ToplamMalzeme = pozMetrajlar.Sum(p => p.Malzeme ?? 0),
                    ToplamTeknikOfisMaliyet = pozMetrajlar.Sum(p => (p.IscilikNakliyeMontaj ?? 0) + (p.Malzeme ?? 0)),
                    ToplamYaklasikMaliyet = pozMetrajlar.Sum(p => p.ToplamYaklasikMaliyet ?? 0),
                    ToplamHamMaliyet = pozMetrajlar.Sum(p => p.ToplamHamMaliyet ?? 0),
                    ToplamMuteahhitKari = pozMetrajlar.Sum(p => p.MuteahhitKari ?? 0), // Contractor profit on HAM MALIYET
                    ToplamHamMaliyetWithKar = pozMetrajlar.Sum(p => p.ToplamHamMaliyetWithKar ?? 0), // HamMaliyet + Kâr
                    PozSayisi = pozMetrajlar.Count(p => p.IscilikNakliyeMontaj.HasValue || p.Malzeme.HasValue)
                };

                return teknikOfisSummary;
            }
            catch
            {
                return new TeknikOfisCostSummaryVM();
            }
        }

        // NEW: Methods for AltYukleniciSozlesme specific operations
        public async Task<List<PozMetraj>> GetPozMetrajsByAltYukleniciSozlesmeAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            try
            {
                return await _pozMetrajReadRepository
                    .GetWhere(p => p.AltYukleniciSozlesmeId == altYukleniciSozlesmeId && p.Durum == CommonStatus.Active)
                    .Include(p => p.Poz)
                    .Include(p => p.IsGrubu)
                    .Include(p => p.AltYukleniciSozlesme)
                        .ThenInclude(a => a.Tedarikci)
                    .OrderBy(p => p.IsGrubu != null ? p.IsGrubu.FullPath : "")
                    .ThenBy(p => p.PozNo)
                    .ThenBy(p => p.Mahal)
                    .ToListAsync(cancellationToken);
            }
            catch
            {
                return new List<PozMetraj>();
            }
        }

        public async Task<TeknikOfisCostSummaryVM> GetAltYukleniciSozlesmeCostSummaryAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            return await GetTeknikOfisCostSummaryAsync(null, altYukleniciSozlesmeId, cancellationToken);
        }

        public async Task NotifyYaklasikMaliyetTotalChangeAsync(long yaklasikMaliyetId, CancellationToken cancellationToken)
        {
            try
            {
                // This is a notification method that tells YaklasikMaliyet to recalculate its totals
                // We'll inject IYaklasikMaliyetService to call its recalculation method
                // For now, we'll implement the recalculation logic here since we have access to the repositories

                await RecalculateYaklasikMaliyetTotalsAsync(yaklasikMaliyetId, cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error notifying YaklasikMaliyet total change: {ex.Message}");
                // Don't throw - this is a notification, not critical
            }
        }

        // NEW: Notification method for AltYukleniciSozlesme
        public async Task NotifyAltYukleniciSozlesmeTotalChangeAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            try
            {
                await RecalculateAltYukleniciSozlesmeTotalsAsync(altYukleniciSozlesmeId, cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error notifying AltYukleniciSozlesme total change: {ex.Message}");
                // Don't throw - this is a notification, not critical
            }
        }

        // UPDATED: Recalculate YaklasikMaliyet totals with separated costs
        private async Task RecalculateYaklasikMaliyetTotalsAsync(long yaklasikMaliyetId, CancellationToken cancellationToken)
        {
            try
            {
                var yaklasikMaliyet = await _yaklasikMaliyetReadRepository.GetWhere(y => y.Id == yaklasikMaliyetId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (yaklasikMaliyet == null)
                    return;

                // Get all active pozmetrajs for this yaklaşık maliyet
                var pozMetrajs = await _pozMetrajReadRepository
                    .GetWhere(p => p.YaklasikMaliyetId == yaklasikMaliyetId &&
                                  p.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet &&
                                  p.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                // Calculate separate totals - NO COMBINING!
                var pozMetrajYaklasikMaliyetTotal = pozMetrajs.Sum(p => p.ToplamYaklasikMaliyet ?? 0);
                var pozMetrajHamMaliyetTotal = pozMetrajs.Sum(p => p.ToplamHamMaliyet ?? 0);
                var pozMetrajHamMaliyetWithKarTotal = pozMetrajs.Sum(p => p.ToplamHamMaliyetWithKar ?? 0);

                // Get DigerGider total (NO change needed here)
                // We need to access DigerGider repository - for now we'll set it to 0
                // In a real implementation, you would inject IDigerGiderReadRepository
                var digerGiderTotal = 0m; // TODO: Calculate from DigerGider repository

                // UPDATED: Store separate totals in YaklasikMaliyet
                // ToplamMaliyet now represents the larger of the two main calculations
                yaklasikMaliyet.ToplamMaliyet = Math.Max(pozMetrajYaklasikMaliyetTotal, pozMetrajHamMaliyetWithKarTotal) + digerGiderTotal;

                // MuteahhitKarTutari is now the sum of all PozMetraj contractor profits
                yaklasikMaliyet.MuteahhitKarTutari = pozMetrajs.Sum(p => p.MuteahhitKari ?? 0);

                // GenelToplam = Whichever is larger (with profit already included in HamMaliyetWithKar)
                yaklasikMaliyet.GenelToplam = yaklasikMaliyet.ToplamMaliyet;
                yaklasikMaliyet.GuncellemeTarih = DateTime.Now;

                Console.WriteLine($"=== YAKLASIK MALIYET RECALCULATION SUMMARY ===");
                Console.WriteLine($"PozMetraj YaklasikMaliyet Total: {pozMetrajYaklasikMaliyetTotal:C}");
                Console.WriteLine($"PozMetraj HamMaliyet Total (no Kâr): {pozMetrajHamMaliyetTotal:C}");
                Console.WriteLine($"PozMetraj HamMaliyet WITH Kâr Total: {pozMetrajHamMaliyetWithKarTotal:C}");
                Console.WriteLine($"DigerGider Total: {digerGiderTotal:C}");
                Console.WriteLine($"ToplamMaliyet (Max of costs + DigerGider): {yaklasikMaliyet.ToplamMaliyet:C}");
                Console.WriteLine($"MuteahhitKarTutari (Sum of PozMetraj Kâr): {yaklasikMaliyet.MuteahhitKarTutari:C}");
                Console.WriteLine($"GenelToplam: {yaklasikMaliyet.GenelToplam:C}");

                await _yaklasikMaliyetWriteRepository.UpdateAsync(yaklasikMaliyet);
                await _yaklasikMaliyetWriteRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in RecalculateYaklasikMaliyetTotalsAsync: {ex.Message}");
                // Ignore recalculation errors to prevent cascading failures
            }
        }

        // UPDATED: Recalculation method for AltYukleniciSozlesme
        private async Task RecalculateAltYukleniciSozlesmeTotalsAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            try
            {
                var altYukleniciSozlesme = await _altYukleniciSozlesmeReadRepository.GetWhere(a => a.Id == altYukleniciSozlesmeId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (altYukleniciSozlesme == null)
                    return;

                // Get all active pozmetrajs for this alt yüklenici sözleşmesi
                var pozMetrajs = await _pozMetrajReadRepository
                    .GetWhere(p => p.AltYukleniciSozlesmeId == altYukleniciSozlesmeId &&
                                  p.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme &&
                                  p.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                // Calculate totals (NO contractor profit for AltYukleniciSozlesme)
                var pozMetrajYaklasikMaliyetTotal = pozMetrajs.Sum(p => p.ToplamYaklasikMaliyet ?? 0);
                var pozMetrajHamMaliyetTotal = pozMetrajs.Sum(p => p.ToplamHamMaliyet ?? 0);

                // Update AltYukleniciSozlesme bedel based on PozMetraj totals
                // Note: Choose the larger value for contract amount
                altYukleniciSozlesme.SozlesmeBedeli = Math.Max(pozMetrajYaklasikMaliyetTotal, pozMetrajHamMaliyetTotal);
                altYukleniciSozlesme.GuncellemeTarih = DateTime.Now;

                Console.WriteLine($"=== ALT YUKLENICI SOZLESME RECALCULATION SUMMARY ===");
                Console.WriteLine($"PozMetraj YaklasikMaliyet Total: {pozMetrajYaklasikMaliyetTotal:C}");
                Console.WriteLine($"PozMetraj HamMaliyet Total: {pozMetrajHamMaliyetTotal:C}");
                Console.WriteLine($"Updated SozlesmeBedeli: {altYukleniciSozlesme.SozlesmeBedeli:C}");

                await _altYukleniciSozlesmeWriteRepository.UpdateAsync(altYukleniciSozlesme);
                await _altYukleniciSozlesmeWriteRepository.SaveAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in RecalculateAltYukleniciSozlesmeTotalsAsync: {ex.Message}");
                // Ignore recalculation errors to prevent cascading failures
            }
        }
    }
}