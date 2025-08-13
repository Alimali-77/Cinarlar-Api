// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Services\AltYukleniciSozlesmeService.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.AltYukleniciSozlesmes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.AltYukleniciPozAtamas;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Bilicisoft.Ozerka.OfferApp.Persistance.Services.PdfComponents;
using System.ComponentModel.DataAnnotations;
using Bilicisoft.Ozerka.OfferApp.Persistance.Services.WordDocumentGenerators;
using Microsoft.Extensions.Logging;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class AltYukleniciSozlesmeService : IAltYukleniciSozlesmeService
    {
        private readonly IAltYukleniciSozlesmeReadRepository _altYukleniciSozlesmeReadRepository;
        private readonly IAltYukleniciSozlesmeWriteRepository _altYukleniciSozlesmeWriteRepository;
        private readonly IAltYukleniciPozAtamaReadRepository _altYukleniciPozAtamaReadRepository;
        private readonly IAltYukleniciPozAtamaWriteRepository _altYukleniciPozAtamaWriteRepository;
        private readonly ISozlesmeReadRepository _sozlesmeReadRepository;
        private readonly ITedarikciReadRepository _tedarikciReadRepository;
        private readonly IPozMetrajReadRepository _pozMetrajReadRepository;
        private readonly IPozMetrajWriteRepository _pozMetrajWriteRepository;
        private readonly IIsGrubuService _isGrubuService;
        private readonly ILogger<AltYukleniciSozlesmeService> _logger;
        private readonly BilicisoftSPKDbContext _context;

        public AltYukleniciSozlesmeService(
            IAltYukleniciSozlesmeReadRepository altYukleniciSozlesmeReadRepository,
            IAltYukleniciSozlesmeWriteRepository altYukleniciSozlesmeWriteRepository,
            IAltYukleniciPozAtamaReadRepository altYukleniciPozAtamaReadRepository,
            IAltYukleniciPozAtamaWriteRepository altYukleniciPozAtamaWriteRepository,
            ISozlesmeReadRepository sozlesmeReadRepository,
            ITedarikciReadRepository tedarikciReadRepository,
            IPozMetrajReadRepository pozMetrajReadRepository,
            IPozMetrajWriteRepository pozMetrajWriteRepository,
            IIsGrubuService isGrubuService,
            ILogger<AltYukleniciSozlesmeService> logger,
            BilicisoftSPKDbContext context)
        {
            _altYukleniciSozlesmeReadRepository = altYukleniciSozlesmeReadRepository;
            _altYukleniciSozlesmeWriteRepository = altYukleniciSozlesmeWriteRepository;
            _altYukleniciPozAtamaReadRepository = altYukleniciPozAtamaReadRepository;
            _altYukleniciPozAtamaWriteRepository = altYukleniciPozAtamaWriteRepository;
            _sozlesmeReadRepository = sozlesmeReadRepository;
            _tedarikciReadRepository = tedarikciReadRepository;
            _pozMetrajReadRepository = pozMetrajReadRepository;
            _pozMetrajWriteRepository = pozMetrajWriteRepository;
            _isGrubuService = isGrubuService;
            _logger = logger;
            _context = context;

            // Configure QuestPDF License
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<(int totalCount, List<AltYukleniciSozlesme> datas)> GetFilterAsync(
            int page, int size, long? sozlesmeId, string query, long? tedarikciId, bool? isAktif,
            CancellationToken cancellationToken)
        {
            var filteredQuery = _altYukleniciSozlesmeReadRepository.GetAll(false)
                .Include(a => a.Sozlesme)
                .ThenInclude(s => s.Proje)
                .ThenInclude(p => p.Musteri)
                .Include(a => a.Sozlesme)
                .ThenInclude(s => s.Sirket)
                .Include(a => a.Tedarikci)
                .Where(a => a.Durum == CommonStatus.Active);

            if (sozlesmeId.HasValue && sozlesmeId.Value > 0)
            {
                filteredQuery = filteredQuery.Where(a => a.SozlesmeId == sozlesmeId.Value);
            }

            if (tedarikciId.HasValue && tedarikciId.Value > 0)
            {
                filteredQuery = filteredQuery.Where(a => a.TedarikciId == tedarikciId.Value);
            }

            if (isAktif.HasValue)
            {
                filteredQuery = filteredQuery.Where(a => a.IsAktif == isAktif.Value);
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                query = query.ToLower();
                filteredQuery = filteredQuery.Where(a =>
                    a.SozlesmeNumarasi.ToLower().Contains(query) ||
                    a.SozlesmeKonusu.ToLower().Contains(query) ||
                    a.Tedarikci.Ad.ToLower().Contains(query) ||
                    a.Tedarikci.Unvan.ToLower().Contains(query) ||
                    a.Sozlesme.SozlesmeKonusu.ToLower().Contains(query) ||
                    a.Sozlesme.Proje.ProjeAdi.ToLower().Contains(query) ||
                    a.Sozlesme.Sirket.Ad.ToLower().Contains(query));
            }

            var totalCount = await filteredQuery.CountAsync(cancellationToken);
            var datas = await filteredQuery
                .OrderByDescending(a => a.EklemeTarih)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return (totalCount, datas);
        }

        public async Task<AltYukleniciSozlesme> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Getting AltYuklenici sozlesme by ID: {Id}", id);

                var altYukleniciSozlesme = await _altYukleniciSozlesmeReadRepository
                    .GetWhere(a => a.Id == id && a.Durum == CommonStatus.Active)
                    .Include(a => a.Sozlesme)
                    .ThenInclude(s => s.Proje)
                    .ThenInclude(p => p.Musteri)
                    .Include(a => a.Sozlesme)
                    .ThenInclude(s => s.Sirket)
                    .Include(a => a.Tedarikci)
                    .FirstOrDefaultAsync(cancellationToken);

                if (altYukleniciSozlesme == null)
                {
                    _logger.LogWarning("AltYuklenici sozlesme not found for ID: {Id}", id);
                }
                else
                {
                    _logger.LogInformation("Successfully retrieved AltYuklenici sozlesme: {Id}", id);
                }

                return altYukleniciSozlesme;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting AltYuklenici sozlesme by ID: {Id}", id);
                throw;
            }
        }

        public async Task<(bool result, long id)> CreateAsync(AltYukleniciSozlesme model, CancellationToken cancellationToken)
        {
            try
            {
                // Validate that the sozlesme exists
                var sozlesme = await _sozlesmeReadRepository.GetWhere(s => s.Id == model.SozlesmeId && s.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (sozlesme == null)
                    return (false, 0);

                // Validate that the tedarikci exists
                var tedarikci = await _tedarikciReadRepository.GetWhere(t => t.Id == model.TedarikciId && t.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (tedarikci == null)
                    return (false, 0);

                // Check contract number uniqueness
                if (!await CheckAltYukleniciSozlesmeNumarasiUniqueAsync(model.SozlesmeNumarasi, null, cancellationToken))
                    return (false, 0);

                // Validate dates
                if (!await ValidateAltYukleniciContractDatesAsync(
                    model.SozlesmeImzaTarihi,
                    model.YerTeslimTarihi,
                    model.SozlesmeBaslangicTarihi,
                    model.SozlesmeBitisTarihi,
                    model.IsinSuresiGun))
                {
                    _logger.LogWarning("Date validation failed for alt yüklenici contract");
                }

                // Validate financial data
                if (!await ValidateAltYukleniciFinancialDataAsync(
                    model.SozlesmeBedeli,
                    model.AvansTutariYuzde,
                    model.AvansKesintisiYuzde,
                    model.KesinTeminatTutari))
                {
                    _logger.LogWarning("Financial validation failed for alt yüklenici contract");
                }

                // Auto-calculate work duration if not provided or invalid
                if (model.IsinSuresiGun <= 0)
                {
                    model.IsinSuresiGun = Math.Max(1, (model.SozlesmeBitisTarihi - model.SozlesmeBaslangicTarihi).Days);
                }

                // Set default values
                model.Durum = CommonStatus.Active;
                model.EklemeTarih = DateTime.Now;
                model.IsAktif = model.IsAktif ?? true;
                model.SozlesmeBedeli = Math.Max(0.01m, model.SozlesmeBedeli);
                model.SozlesmeNumarasi = model.SozlesmeNumarasi ?? "";
                model.SozlesmeKonusu = model.SozlesmeKonusu ?? "";
                model.Notlar = model.Notlar ?? "";

                // Ensure percentage fields are within valid range
                model.AvansTutariYuzde = Math.Max(0, Math.Min(100, model.AvansTutariYuzde));
                model.AvansKesintisiYuzde = Math.Max(0, Math.Min(100, model.AvansKesintisiYuzde));

                // Ensure non-negative values
                model.KesinTeminatTutari = Math.Max(0, model.KesinTeminatTutari);

                (bool result, AltYukleniciSozlesme entity) = await _altYukleniciSozlesmeWriteRepository.InsertAsync(model, cancellationToken);

                if (result)
                {
                    await _altYukleniciSozlesmeWriteRepository.SaveAsync();
                    return (true, entity.Id);
                }

                return (false, 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating AltYuklenici sozlesme");
                return (false, 0);
            }
        }

        public async Task<bool> UpdateAsync(AltYukleniciSozlesme model, CancellationToken cancellationToken)
        {
            var existingAltYukleniciSozlesme = await _altYukleniciSozlesmeReadRepository.GetWhere(a => a.Id == model.Id && a.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingAltYukleniciSozlesme == null)
                return false;

            // Validate tedarikci exists
            var tedarikci = await _tedarikciReadRepository.GetWhere(t => t.Id == model.TedarikciId && t.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (tedarikci == null)
                return false;

            // Check contract number uniqueness (excluding current record)
            if (!await CheckAltYukleniciSozlesmeNumarasiUniqueAsync(model.SozlesmeNumarasi, model.Id, cancellationToken))
                return false;

            // Validate dates
            if (!await ValidateAltYukleniciContractDatesAsync(
                model.SozlesmeImzaTarihi,
                model.YerTeslimTarihi,
                model.SozlesmeBaslangicTarihi,
                model.SozlesmeBitisTarihi,
                model.IsinSuresiGun))
                return false;

            // Validate financial data
            if (!await ValidateAltYukleniciFinancialDataAsync(
                model.SozlesmeBedeli,
                model.AvansTutariYuzde,
                model.AvansKesintisiYuzde,
                model.KesinTeminatTutari))
                return false;

            // Update all fields
            existingAltYukleniciSozlesme.TedarikciId = model.TedarikciId;
            existingAltYukleniciSozlesme.SozlesmeNumarasi = model.SozlesmeNumarasi;
            existingAltYukleniciSozlesme.SozlesmeKonusu = model.SozlesmeKonusu;
            existingAltYukleniciSozlesme.SozlesmeImzaTarihi = model.SozlesmeImzaTarihi;
            existingAltYukleniciSozlesme.SozlesmeBaslangicTarihi = model.SozlesmeBaslangicTarihi;
            existingAltYukleniciSozlesme.SozlesmeBitisTarihi = model.SozlesmeBitisTarihi;
            existingAltYukleniciSozlesme.EnumSozlesmeTuru = model.EnumSozlesmeTuru;
            existingAltYukleniciSozlesme.EnumSozlesmeImzaDurumu = model.EnumSozlesmeImzaDurumu;
            existingAltYukleniciSozlesme.EnumDovizTuru = model.EnumDovizTuru;
            existingAltYukleniciSozlesme.EnumOdemeSekli = model.EnumOdemeSekli;
            existingAltYukleniciSozlesme.SozlesmeBedeli = model.SozlesmeBedeli;
            existingAltYukleniciSozlesme.IsinSuresiGun = model.IsinSuresiGun == 0 ?
                (model.SozlesmeBitisTarihi - model.SozlesmeBaslangicTarihi).Days : model.IsinSuresiGun;
            existingAltYukleniciSozlesme.YerTeslimTarihi = model.YerTeslimTarihi;
            existingAltYukleniciSozlesme.AvansTutariYuzde = model.AvansTutariYuzde;
            existingAltYukleniciSozlesme.AvansKesintisiYuzde = model.AvansKesintisiYuzde;
            existingAltYukleniciSozlesme.EnumKesinTeminatTuru = model.EnumKesinTeminatTuru;
            existingAltYukleniciSozlesme.KesinTeminatTarihi = model.KesinTeminatTarihi;
            existingAltYukleniciSozlesme.KesinTeminatTutari = model.KesinTeminatTutari;
            existingAltYukleniciSozlesme.EnumAvansTeminatTuru = model.EnumAvansTeminatTuru;
            existingAltYukleniciSozlesme.AvansTeminatTarihi = model.AvansTeminatTarihi;
            existingAltYukleniciSozlesme.Notlar = model.Notlar;
            existingAltYukleniciSozlesme.IsAktif = model.IsAktif;
            existingAltYukleniciSozlesme.GuncellemeTarih = DateTime.Now;

            bool result = await _altYukleniciSozlesmeWriteRepository.UpdateAsync(existingAltYukleniciSozlesme);

            if (result)
                await _altYukleniciSozlesmeWriteRepository.SaveAsync();

            return result;
        }

        // PDF and Document Generation Methods
        public async Task<byte[]> GenerateAltYukleniciSozlesmeKapakAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Generating HTML report for AltYuklenici sozlesme: {Id}", altYukleniciSozlesmeId);

                var altYukleniciSozlesme = await GetByIdAsync(altYukleniciSozlesmeId, cancellationToken);

                if (altYukleniciSozlesme == null)
                {
                    _logger.LogWarning("AltYuklenici sozlesme not found for HTML generation: {Id}", altYukleniciSozlesmeId);
                    return null;
                }

                var culture = new CultureInfo("tr-TR");

                // Generate comprehensive alt yüklenici contract information report
                string kapakHtml = GenerateAltYukleniciHtmlReport(altYukleniciSozlesme, culture);

                // Convert HTML to bytes
                byte[] kapakBytes = Encoding.UTF8.GetBytes(kapakHtml);

                _logger.LogInformation("Successfully generated HTML report for AltYuklenici sozlesme: {Id}", altYukleniciSozlesmeId);
                return kapakBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating HTML report for AltYuklenici sozlesme: {Id}", altYukleniciSozlesmeId);
                throw;
            }
        }

        public async Task<byte[]> GenerateCompactAltYukleniciSozlesmePdfAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Generating PDF for AltYuklenici sozlesme: {Id}", altYukleniciSozlesmeId);

                var altYukleniciSozlesme = await GetByIdAsync(altYukleniciSozlesmeId, cancellationToken);

                if (altYukleniciSozlesme == null)
                {
                    _logger.LogWarning("AltYuklenici sozlesme not found for PDF generation: {Id}", altYukleniciSozlesmeId);
                    return null;
                }

                var culture = new CultureInfo("tr-TR");

                // Generate single-page PDF using QuestPDF with the new compact document
                var document = new CompactAltYukleniciSozlesmeReportDocument(altYukleniciSozlesme, culture);
                var pdfBytes = document.GeneratePdf();

                _logger.LogInformation("Successfully generated PDF for AltYuklenici sozlesme: {Id}, Size: {Size} bytes", altYukleniciSozlesmeId, pdfBytes.Length);
                return pdfBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating PDF for AltYuklenici sozlesme: {Id}", altYukleniciSozlesmeId);
                throw new Exception($"Alt yüklenici PDF oluşturma hatası: {ex.Message}", ex);
            }
        }

        public async Task<byte[]> GenerateModernAltYukleniciSozlesmePdfAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            return await GenerateCompactAltYukleniciSozlesmePdfAsync(altYukleniciSozlesmeId, cancellationToken);
        }

        public async Task<byte[]> GenerateCompleteAltYukleniciSozlesmeWordAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Generating complete Word document for AltYuklenici sozlesme: {Id}", altYukleniciSozlesmeId);

                var altYukleniciSozlesme = await GetByIdAsync(altYukleniciSozlesmeId, cancellationToken);
                if (altYukleniciSozlesme == null)
                {
                    _logger.LogWarning("AltYuklenici sozlesme not found for Word generation: {Id}", altYukleniciSozlesmeId);
                    return null;
                }

                var wordGenerator = new CompleteAltYukleniciSozlesmeWordGenerator();
                var wordBytes = wordGenerator.GenerateCompleteAltYukleniciSozlesmeWord(altYukleniciSozlesme);

                _logger.LogInformation("Successfully generated Word document for AltYuklenici sozlesme: {Id}, Size: {Size} bytes", altYukleniciSozlesmeId, wordBytes.Length);
                return wordBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating Word document for AltYuklenici sozlesme: {Id}", altYukleniciSozlesmeId);
                throw new Exception($"Alt yüklenici tam Word belgesi oluşturma hatası: {ex.Message}", ex);
            }
        }

        public async Task<AltYukleniciSozlesmeBilgileriRaporuVM> GetAltYukleniciSozlesmeBilgileriRaporuAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            var altYukleniciSozlesme = await GetByIdAsync(altYukleniciSozlesmeId, cancellationToken);
            if (altYukleniciSozlesme == null) return null;

            var culture = new CultureInfo("tr-TR");

            return new AltYukleniciSozlesmeBilgileriRaporuVM
            {
                SozlesmeNo = altYukleniciSozlesme.SozlesmeNumarasi,
                AnaSozlesmeNo = altYukleniciSozlesme.Sozlesme?.SozlesmeNumarasi ?? "",
                Isveren = altYukleniciSozlesme.Sozlesme?.Sirket?.Ad ?? "", // İşveren = Sirket
                IsverenBilgileri = GetIsverenDetails(altYukleniciSozlesme), // Sirket details
                AltYuklenici = altYukleniciSozlesme.Tedarikci?.Ad ?? "", // Alt Yüklenici = Tedarikci
                AltYukleniciBilgileri = GetAltYukleniciDetails(altYukleniciSozlesme), // Tedarikci details
                SozlesmeninKonusu = altYukleniciSozlesme.SozlesmeKonusu,
                SozlesmeninCinsi = GetEnumDisplayName(altYukleniciSozlesme.EnumSozlesmeTuru),
                SozlesmeImzaTarihi = altYukleniciSozlesme.SozlesmeImzaTarihi.ToString("dd/MM/yyyy", culture),
                YerTeslimTarihi = altYukleniciSozlesme.YerTeslimTarihi?.ToString("dd/MM/yyyy", culture) ?? "-",
                IsinSuresi = $"{altYukleniciSozlesme.IsinSuresiGun} gün",
                IsinBitisTarihi = altYukleniciSozlesme.SozlesmeBitisTarihi.ToString("dd/MM/yyyy", culture),
                SozlesmeBedeli = $"{altYukleniciSozlesme.SozlesmeBedeli.ToString("N2", culture)} {GetEnumDisplayName(altYukleniciSozlesme.EnumDovizTuru)}",
                AvansTutari = $"{altYukleniciSozlesme.AvansTutariYuzde.ToString("N2", culture)}% ({altYukleniciSozlesme.AvansTutari.ToString("N2", culture)} {GetEnumDisplayName(altYukleniciSozlesme.EnumDovizTuru)})",
                AvansKesintisi = $"{altYukleniciSozlesme.AvansKesintisiYuzde.ToString("N2", culture)}% ({altYukleniciSozlesme.AvansKesintisi.ToString("N2", culture)} {GetEnumDisplayName(altYukleniciSozlesme.EnumDovizTuru)})",
                KesinTeminatMektubu = $"{altYukleniciSozlesme.KesinTeminatTutari.ToString("N2", culture)} {GetEnumDisplayName(altYukleniciSozlesme.EnumDovizTuru)} - {GetEnumDisplayName(altYukleniciSozlesme.EnumKesinTeminatTuru)}",
                AvansTeminatMektubu = altYukleniciSozlesme.AvansTeminatTarihi.HasValue ?
                    $"{GetEnumDisplayName(altYukleniciSozlesme.EnumAvansTeminatTuru)} - {altYukleniciSozlesme.AvansTeminatTarihi.Value.ToString("dd/MM/yyyy", culture)}" : "-",
                OdemeSekli = GetEnumDisplayName(altYukleniciSozlesme.EnumOdemeSekli),
                DovizTuru = GetEnumDisplayName(altYukleniciSozlesme.EnumDovizTuru),
                NetOdenecekTutar = $"{(altYukleniciSozlesme.SozlesmeBedeli - altYukleniciSozlesme.AvansKesintisi).ToString("N2", culture)} {GetEnumDisplayName(altYukleniciSozlesme.EnumDovizTuru)}",
                ProjeAdi = altYukleniciSozlesme.Sozlesme?.Proje?.ProjeAdi ?? "",
                Notlar = altYukleniciSozlesme.Notlar
            };
        }

        // Validation Methods
        public async Task<bool> ValidateAltYukleniciContractDatesAsync(DateTime sozlesmeImzaTarihi, DateTime? yerTeslimTarihi, DateTime sozlesmeBaslangicTarihi, DateTime sozlesmeBitisTarihi, int isinSuresiGun)
        {
            // Start date should be before end date
            if (sozlesmeBaslangicTarihi >= sozlesmeBitisTarihi)
                return false;

            // Work duration should be positive if provided
            if (isinSuresiGun < 0)
                return false;

            return true;
        }

        public async Task<bool> ValidateAltYukleniciFinancialDataAsync(decimal sozlesmeBedeli, decimal avansTutariYuzde, decimal avansKesintisiYuzde, decimal kesinTeminatTutari)
        {
            // Contract amount should be positive
            if (sozlesmeBedeli <= 0)
                return false;

            // Percentages should be within valid range (0-100)
            if (avansTutariYuzde < 0 || avansTutariYuzde > 100)
                return false;

            if (avansKesintisiYuzde < 0 || avansKesintisiYuzde > 100)
                return false;

            // Guarantee amount should be non-negative
            if (kesinTeminatTutari < 0)
                return false;

            return true;
        }

        public async Task<bool> CheckAltYukleniciSozlesmeNumarasiUniqueAsync(string sozlesmeNumarasi, long? excludeId, CancellationToken cancellationToken)
        {
            var query = _altYukleniciSozlesmeReadRepository.GetWhere(a => a.SozlesmeNumarasi == sozlesmeNumarasi && a.Durum == CommonStatus.Active);

            if (excludeId.HasValue)
            {
                query = query.Where(a => a.Id != excludeId.Value);
            }

            return !await query.AnyAsync(cancellationToken);
        }

        // Financial Calculations
        public async Task<AltYukleniciFinancialCalculationResultModel> CalculateAltYukleniciFinancialAmountsAsync(AltYukleniciFinancialCalculationModel model)
        {
            return new AltYukleniciFinancialCalculationResultModel
            {
                AvansTutari = model.SozlesmeBedeli * model.AvansTutariYuzde / 100,
                AvansKesintisi = model.SozlesmeBedeli * model.AvansKesintisiYuzde / 100,
                KesinTeminatTutari = model.KesinTeminatTutari,
                NetOdenecekTutar = model.SozlesmeBedeli - (model.SozlesmeBedeli * model.AvansKesintisiYuzde / 100)
            };
        }

        public async Task<ContractDateValidationResultModel> ValidateAltYukleniciContractDatesAsync(ContractDateValidationModel model)
        {
            var errors = new List<string>();

            if (model.SozlesmeImzaTarihi > model.SozlesmeBaslangicTarihi)
                errors.Add("İmza tarihi başlangıç tarihinden büyük olamaz");

            if (model.YerTeslimTarihi.HasValue && model.YerTeslimTarihi > model.SozlesmeBaslangicTarihi)
                errors.Add("Yer teslim tarihi başlangıç tarihinden büyük olamaz");

            if (model.SozlesmeBaslangicTarihi >= model.SozlesmeBitisTarihi)
                errors.Add("Başlangıç tarihi bitiş tarihinden küçük olmalıdır");

            var calculatedDuration = (model.SozlesmeBitisTarihi - model.SozlesmeBaslangicTarihi).Days;
            if (model.IsinSuresiGun > 0 && Math.Abs(calculatedDuration - model.IsinSuresiGun) > 1)
                errors.Add("İş süresi hesaplanan süre ile uyumlu değil");

            return new ContractDateValidationResultModel
            {
                IsValid = errors.Count == 0,
                Errors = errors,
                CalculatedDuration = calculatedDuration,
                Message = errors.Count == 0 ? "Tarihler geçerli." : "Lütfen tarihleri kontrol edin."
            };
        }

        public async Task<AltYukleniciContractSummaryModel> GetAltYukleniciContractSummaryAsync(long? sozlesmeId = null, long? tedarikciId = null)
        {
            var query = _altYukleniciSozlesmeReadRepository.GetAll(false)
                .Include(a => a.Sozlesme)
                .ThenInclude(s => s.Proje)
                .Include(a => a.Tedarikci)
                .Where(a => a.Durum == CommonStatus.Active);

            if (sozlesmeId.HasValue)
                query = query.Where(a => a.SozlesmeId == sozlesmeId.Value);

            if (tedarikciId.HasValue)
                query = query.Where(a => a.TedarikciId == tedarikciId.Value);

            var contracts = await query.ToListAsync();

            return new AltYukleniciContractSummaryModel
            {
                TotalAltYukleniciContracts = contracts.Count,
                ActiveAltYukleniciContracts = contracts.Count(a => a.IsAktif == true),
                SignedAltYukleniciContracts = contracts.Count(a => a.EnumSozlesmeImzaDurumu == EnumSozlesmeImzaDurumu.Imzalandi),
                PendingSignatureAltYukleniciContracts = contracts.Count(a => a.EnumSozlesmeImzaDurumu == EnumSozlesmeImzaDurumu.ImzaBekliyor),
                ExpiringAltYukleniciContracts = contracts.Count(a => (a.SozlesmeBitisTarihi - DateTime.Now).Days <= 30 && (a.SozlesmeBitisTarihi - DateTime.Now).Days >= 0),
                TotalAltYukleniciContractValue = contracts.Sum(a => a.SozlesmeBedeli),
                TotalAltYukleniciNetPayable = contracts.Sum(a => a.SozlesmeBedeli - a.AvansKesintisi),
                TotalAltYukleniciDeductions = contracts.Sum(a => a.AvansKesintisi),
                ContractsByMainSozlesmes = contracts.GroupBy(a => new { a.SozlesmeId, SozlesmeNumarasi = a.Sozlesme?.SozlesmeNumarasi ?? "", ProjeAdi = a.Sozlesme?.Proje?.ProjeAdi ?? "" })
                    .Select(g => new AltYukleniciContractsBySozlesmeModel
                    {
                        SozlesmeId = g.Key.SozlesmeId,
                        SozlesmeNumarasi = g.Key.SozlesmeNumarasi,
                        ProjeAdi = g.Key.ProjeAdi,
                        AltYukleniciContractCount = g.Count(),
                        TotalValue = g.Sum(a => a.SozlesmeBedeli)
                    }).ToList(),
                ContractsByTedarikcis = contracts.GroupBy(a => new { a.TedarikciId, TedarikciAd = a.Tedarikci?.Ad ?? "" })
                    .Select(g => new AltYukleniciContractsByTedarikciModel
                    {
                        TedarikciId = g.Key.TedarikciId,
                        TedarikciAd = g.Key.TedarikciAd,
                        AltYukleniciContractCount = g.Count(),
                        TotalValue = g.Sum(a => a.SozlesmeBedeli)
                    }).ToList()
            };
        }

        public async Task<List<AltYukleniciSozlesmeListVM>> GetExpiringAltYukleniciSozlesmesAsync(int daysFromNow = 30)
        {
            var expiringDate = DateTime.Now.AddDays(daysFromNow);

            var contracts = await _altYukleniciSozlesmeReadRepository.GetAll(false)
                .Include(a => a.Sozlesme)
                .ThenInclude(s => s.Proje)
                .Include(a => a.Tedarikci)
                .Where(a => a.Durum == CommonStatus.Active &&
                           a.IsAktif == true &&
                           a.SozlesmeBitisTarihi <= expiringDate)
                .OrderBy(a => a.SozlesmeBitisTarihi)
                .ToListAsync();

            return contracts.Select(a => new AltYukleniciSozlesmeListVM
            {
                Id = a.Id,
                SozlesmeId = a.SozlesmeId,
                TedarikciId = a.TedarikciId,
                TedarikciAd = a.Tedarikci?.Ad ?? "",
                SozlesmeNumarasi = a.SozlesmeNumarasi,
                SozlesmeKonusu = a.SozlesmeKonusu,
                SozlesmeBedeli = a.SozlesmeBedeli,
                SozlesmeImzaTarihi = a.SozlesmeImzaTarihi,
                SozlesmeBaslangicTarihi = a.SozlesmeBaslangicTarihi,
                SozlesmeBitisTarihi = a.SozlesmeBitisTarihi,
                EnumSozlesmeTuru = a.EnumSozlesmeTuru,
                EnumSozlesmeTuruAd = GetEnumDisplayName(a.EnumSozlesmeTuru),
                EnumSozlesmeImzaDurumu = a.EnumSozlesmeImzaDurumu,
                EnumSozlesmeImzaDurumuAd = GetEnumDisplayName(a.EnumSozlesmeImzaDurumu),
                EnumDovizTuru = a.EnumDovizTuru,
                EnumDovizTuruAd = GetEnumDisplayName(a.EnumDovizTuru),
                EnumOdemeSekli = a.EnumOdemeSekli,
                EnumOdemeSekliAd = GetEnumDisplayName(a.EnumOdemeSekli),
                EnumKesinTeminatTuru = a.EnumKesinTeminatTuru,
                EnumKesinTeminatTuruAd = GetEnumDisplayName(a.EnumKesinTeminatTuru),
                EnumAvansTeminatTuru = a.EnumAvansTeminatTuru,
                EnumAvansTeminatTuruAd = GetEnumDisplayName(a.EnumAvansTeminatTuru),
                IsAktif = a.IsAktif ?? true,
                EklemeTarih = a.EklemeTarih,
                Durum = a.Durum,
                AtananPozSayisi = a.AltYukleniciPozAtamas?.Count ?? 0,
                AnaSozlesmeNumarasi = a.Sozlesme?.SozlesmeNumarasi ?? "",
                ProjeAdi = a.Sozlesme?.Proje?.ProjeAdi ?? ""
            }).ToList();
        }

        // Bulk Operations
        public async Task<BulkContractOperationResultModel> BulkGenerateAltYukleniciWordDocumentsAsync(BulkContractOperationModel model)
        {
            var results = new List<BulkContractOperationItemResult>();

            foreach (var altYukleniciSozlesmeId in model.SozlesmeIds)
            {
                try
                {
                    var wordBytes = await GenerateCompleteAltYukleniciSozlesmeWordAsync(altYukleniciSozlesmeId, CancellationToken.None);

                    if (wordBytes != null && wordBytes.Length > 0)
                    {
                        results.Add(new BulkContractOperationItemResult
                        {
                            SozlesmeId = altYukleniciSozlesmeId,
                            IsSuccess = true,
                            FileName = $"alt_yuklenici_sozlesme_{altYukleniciSozlesmeId}_{DateTime.Now:yyyyMMdd_HHmmss}.docx",
                            FileData = Convert.ToBase64String(wordBytes)
                        });
                    }
                    else
                    {
                        results.Add(new BulkContractOperationItemResult
                        {
                            SozlesmeId = altYukleniciSozlesmeId,
                            IsSuccess = false,
                            ErrorMessage = "Alt yüklenici sözleşmesi bulunamadı."
                        });
                    }
                }
                catch (Exception ex)
                {
                    results.Add(new BulkContractOperationItemResult
                    {
                        SozlesmeId = altYukleniciSozlesmeId,
                        IsSuccess = false,
                        ErrorMessage = ex.Message
                    });
                }
            }

            return new BulkContractOperationResultModel
            {
                Message = "Toplu alt yüklenici Word belgesi oluşturma işlemi tamamlandı.",
                Results = results,
                SuccessCount = results.Count(r => r.IsSuccess),
                FailCount = results.Count(r => !r.IsSuccess)
            };
        }

        public async Task<BulkContractOperationResultModel> BulkGenerateAltYukleniciPdfDocumentsAsync(BulkContractOperationModel model)
        {
            var results = new List<BulkContractOperationItemResult>();

            foreach (var altYukleniciSozlesmeId in model.SozlesmeIds)
            {
                try
                {
                    var pdfBytes = await GenerateCompactAltYukleniciSozlesmePdfAsync(altYukleniciSozlesmeId, CancellationToken.None);

                    if (pdfBytes != null && pdfBytes.Length > 0)
                    {
                        results.Add(new BulkContractOperationItemResult
                        {
                            SozlesmeId = altYukleniciSozlesmeId,
                            IsSuccess = true,
                            FileName = $"alt_yuklenici_raporu_{altYukleniciSozlesmeId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                            FileData = Convert.ToBase64String(pdfBytes)
                        });
                    }
                    else
                    {
                        results.Add(new BulkContractOperationItemResult
                        {
                            SozlesmeId = altYukleniciSozlesmeId,
                            IsSuccess = false,
                            ErrorMessage = "Alt yüklenici sözleşmesi bulunamadı."
                        });
                    }
                }
                catch (Exception ex)
                {
                    results.Add(new BulkContractOperationItemResult
                    {
                        SozlesmeId = altYukleniciSozlesmeId,
                        IsSuccess = false,
                        ErrorMessage = ex.Message
                    });
                }
            }

            return new BulkContractOperationResultModel
            {
                Message = "Toplu alt yüklenici PDF belgesi oluşturma işlemi tamamlandı.",
                Results = results,
                SuccessCount = results.Count(r => r.IsSuccess),
                FailCount = results.Count(r => !r.IsSuccess)
            };
        }

        // Poz Assignment Methods (Implementation from AltYukleniciService)
        public async Task<bool> AssignPozToAltYukleniciAsync(long altYukleniciSozlesmeId, List<long> pozMetrajIds, CancellationToken cancellationToken)
        {
            // Convert to partial assignments with full quantities
            var partialAssignments = new List<PartialPozAssignmentModel>();

            foreach (var pozMetrajId in pozMetrajIds)
            {
                var availableQuantity = await GetAvailableQuantityAsync(pozMetrajId, cancellationToken);
                if (availableQuantity > 0)
                {
                    partialAssignments.Add(new PartialPozAssignmentModel
                    {
                        PozMetrajId = pozMetrajId,
                        AssignedMiktar = availableQuantity,
                        CustomBirimFiyat = null,
                        Notlar = ""
                    });
                }
            }

            return await AssignPartialPozToAltYukleniciAsync(altYukleniciSozlesmeId, partialAssignments, cancellationToken);
        }

        public async Task<bool> AssignPartialPozToAltYukleniciAsync(long altYukleniciSozlesmeId, List<PartialPozAssignmentModel> assignments, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Assigning {Count} partial pozlar to AltYuklenici {Id}", assignments.Count, altYukleniciSozlesmeId);

                // Validate alt yuklenici exists
                var altYukleniciSozlesme = await _altYukleniciSozlesmeReadRepository
                    .GetWhere(a => a.Id == altYukleniciSozlesmeId && a.Durum == CommonStatus.Active)
                    .Include(a => a.Sozlesme)
                    .FirstOrDefaultAsync(cancellationToken);

                if (altYukleniciSozlesme == null)
                {
                    _logger.LogWarning("AltYuklenici sozlesme not found: {Id}", altYukleniciSozlesmeId);
                    return false;
                }

                using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

                try
                {
                    foreach (var assignment in assignments)
                    {
                        // Get PozMetraj
                        var pozMetraj = await _pozMetrajReadRepository
                            .GetWhere(p => p.Id == assignment.PozMetrajId && p.Durum == CommonStatus.Active)
                            .Include(p => p.IsGrubu)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (pozMetraj == null)
                        {
                            _logger.LogWarning("PozMetraj not found: {Id}", assignment.PozMetrajId);
                            continue;
                        }

                        // Validate available quantity
                        var availableQuantity = await GetAvailableQuantityAsync(assignment.PozMetrajId, cancellationToken);
                        if (assignment.AssignedMiktar > availableQuantity)
                        {
                            _logger.LogWarning("Insufficient quantity for PozMetraj {Id}. Requested: {Requested}, Available: {Available}",
                                assignment.PozMetrajId, assignment.AssignedMiktar, availableQuantity);
                            continue;
                        }

                        // Create assignment
                        var pozAtama = new AltYukleniciPozAtama
                        {
                            AltYukleniciSozlesmeId = altYukleniciSozlesmeId,
                            PozMetrajId = assignment.PozMetrajId,
                            IsGrubuId = pozMetraj.IsGrubuId,
                            Miktar = assignment.AssignedMiktar,
                            BirimFiyat = assignment.CustomBirimFiyat ?? pozMetraj.BirimFiyat,
                            ToplamTutar = assignment.AssignedMiktar * (assignment.CustomBirimFiyat ?? pozMetraj.BirimFiyat),
                            OriginalMiktar = pozMetraj.Miktar,
                            OriginalBirimFiyat = pozMetraj.BirimFiyat,
                            KalanMiktar = availableQuantity - assignment.AssignedMiktar,
                            AtamaTarihi = DateTime.Now,
                            Notlar = assignment.Notlar ?? "",
                            Durum = CommonStatus.Active,
                            EklemeTarih = DateTime.Now
                        };

                        await _altYukleniciPozAtamaWriteRepository.InsertAsync(pozAtama, cancellationToken);
                    }

                    await _altYukleniciPozAtamaWriteRepository.SaveAsync();

                    // Update contract total
                    await UpdateContractTotalAsync(altYukleniciSozlesmeId, cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    _logger.LogInformation("Successfully assigned {Count} partial pozlar to AltYuklenici {Id}", assignments.Count, altYukleniciSozlesmeId);
                    return true;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    _logger.LogError(ex, "Error during partial assignment transaction");
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AssignPartialPozToAltYukleniciAsync");
                return false;
            }
        }

        public async Task<bool> RemovePozFromAltYukleniciAsync(long altYukleniciPozAtamaId, CancellationToken cancellationToken)
        {
            var pozAtama = await _altYukleniciPozAtamaReadRepository.GetWhere(a => a.Id == altYukleniciPozAtamaId)
                .FirstOrDefaultAsync(cancellationToken);

            if (pozAtama == null)
                return false;

            long altYukleniciSozlesmeId = pozAtama.AltYukleniciSozlesmeId;

            pozAtama.Durum = CommonStatus.Deactive;
            pozAtama.GuncellemeTarih = DateTime.Now;

            bool result = await _altYukleniciPozAtamaWriteRepository.UpdateAsync(pozAtama);

            if (result)
            {
                await _altYukleniciPozAtamaWriteRepository.SaveAsync();
                await UpdateContractTotalAsync(altYukleniciSozlesmeId, cancellationToken);
                return true;
            }

            return false;
        }

        public async Task<bool> UpdateAssignedPozAsync(long pozAtamaId, decimal miktar, decimal birimFiyat, string notlar, CancellationToken cancellationToken)
        {
            try
            {
                var pozAtama = await _altYukleniciPozAtamaReadRepository
                    .GetWhere(a => a.Id == pozAtamaId && a.Durum == CommonStatus.Active)
                    .Include(a => a.PozMetraj)
                    .FirstOrDefaultAsync(cancellationToken);

                if (pozAtama == null)
                {
                    _logger.LogWarning("PozAtama not found: {Id}", pozAtamaId);
                    return false;
                }

                // Validate new quantity doesn't exceed available
                var currentAssignedToOthers = await _altYukleniciPozAtamaReadRepository
                    .GetWhere(a => a.PozMetrajId == pozAtama.PozMetrajId &&
                                  a.Id != pozAtamaId &&
                                  a.Durum == CommonStatus.Active)
                    .SumAsync(a => a.Miktar, cancellationToken);

                var availableForThisAssignment = pozAtama.OriginalMiktar - currentAssignedToOthers;

                if (miktar > availableForThisAssignment)
                {
                    _logger.LogWarning("Insufficient quantity for update. Requested: {Requested}, Available: {Available}",
                        miktar, availableForThisAssignment);
                    return false;
                }

                // Update assignment
                pozAtama.Miktar = miktar;
                pozAtama.BirimFiyat = birimFiyat;
                pozAtama.ToplamTutar = miktar * birimFiyat;
                pozAtama.KalanMiktar = availableForThisAssignment - miktar;
                pozAtama.Notlar = notlar ?? "";
                pozAtama.GuncellemeTarih = DateTime.Now;

                await _altYukleniciPozAtamaWriteRepository.UpdateAsync(pozAtama);
                await _altYukleniciPozAtamaWriteRepository.SaveAsync();

                // Update contract total
                await UpdateContractTotalAsync(pozAtama.AltYukleniciSozlesmeId, cancellationToken);

                _logger.LogInformation("Successfully updated PozAtama {Id}", pozAtamaId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating assigned poz {Id}", pozAtamaId);
                return false;
            }
        }

        public async Task<List<AltYukleniciPozAtama>> GetAltYukleniciPozAtamasAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            var pozAtamas = await _altYukleniciPozAtamaReadRepository
                .GetWhere(a => a.AltYukleniciSozlesmeId == altYukleniciSozlesmeId && a.Durum == CommonStatus.Active)
                .Include(a => a.PozMetraj)
                .Include(a => a.IsGrubu)
                .OrderBy(a => a.IsGrubu != null ? a.IsGrubu.FullPath : "")
                .ThenBy(a => a.PozMetraj.PozNo)
                .ToListAsync(cancellationToken);

            return pozAtamas;
        }

        public async Task<List<PozMetrajWithoutAltYukleniciVM>> GetPozMetrajWithoutAltYukleniciAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                // Get the project's sozlesme
                var sozlesme = await _sozlesmeReadRepository
                    .GetWhere(s => s.ProjeId == projeId && s.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (sozlesme == null)
                    return new List<PozMetrajWithoutAltYukleniciVM>();

                // Get all pozmetrajs for this project
                var allPozMetrajs = await _pozMetrajReadRepository
                    .GetWhere(p => p.YaklasikMaliyet.ProjeId == projeId && p.Durum == CommonStatus.Active)
                    .Include(p => p.IsGrubu)
                    .ToListAsync(cancellationToken);

                var result = new List<PozMetrajWithoutAltYukleniciVM>();

                foreach (var pozMetraj in allPozMetrajs)
                {
                    var assignedQuantity = await _altYukleniciPozAtamaReadRepository
                        .GetWhere(a => a.PozMetrajId == pozMetraj.Id && a.Durum == CommonStatus.Active)
                        .SumAsync(a => a.Miktar, cancellationToken);

                    var availableQuantity = pozMetraj.Miktar - assignedQuantity;

                    // Only include if there's available quantity
                    if (availableQuantity > 0)
                    {
                        result.Add(new PozMetrajWithoutAltYukleniciVM
                        {
                            Id = pozMetraj.Id,
                            IsGrubuId = pozMetraj.IsGrubuId,
                            IsGrubuAd = pozMetraj.IsGrubu?.Ad ?? "",
                            IsGrubuFullPath = pozMetraj.IsGrubu?.FullPath ?? "",
                            PozNo = pozMetraj.PozNo,
                            ImalatinCinsi = pozMetraj.ImalatinCinsi,
                            Mahal = pozMetraj.Mahal,
                            EnumBirim = pozMetraj.EnumBirim,
                            EnumBirimAd = pozMetraj.EnumBirim.ToString(),
                            OriginalMiktar = pozMetraj.Miktar,
                            AssignedMiktar = assignedQuantity,
                            AvailableMiktar = availableQuantity,
                            BirimFiyat = pozMetraj.BirimFiyat,
                            ToplamTutar = availableQuantity * pozMetraj.BirimFiyat,
                            IsSelected = false,
                            SelectedMiktar = 0,
                            CustomBirimFiyat = null
                        });
                    }
                }

                return result.OrderBy(p => p.IsGrubuFullPath).ThenBy(p => p.PozNo).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PozMetraj without AltYuklenici for project {ProjectId}", projeId);
                return new List<PozMetrajWithoutAltYukleniciVM>();
            }
        }

        public async Task<decimal> GetAvailableQuantityAsync(long pozMetrajId, CancellationToken cancellationToken)
        {
            try
            {
                var pozMetraj = await _pozMetrajReadRepository
                    .GetWhere(p => p.Id == pozMetrajId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (pozMetraj == null)
                    return 0;

                var totalAssigned = await _altYukleniciPozAtamaReadRepository
                    .GetWhere(a => a.PozMetrajId == pozMetrajId && a.Durum == CommonStatus.Active)
                    .SumAsync(a => a.Miktar, cancellationToken);

                return Math.Max(0, pozMetraj.Miktar - totalAssigned);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating available quantity for PozMetraj {Id}", pozMetrajId);
                return 0;
            }
        }

        public async Task<AltYukleniciSozlesmeDetailVM> GetAltYukleniciSozlesmeDetailAsync(long id, CancellationToken cancellationToken)
        {
            var altYukleniciSozlesme = await GetByIdAsync(id, cancellationToken);
            if (altYukleniciSozlesme == null)
                return null;

            var detail = new AltYukleniciSozlesmeDetailVM
            {
                Id = altYukleniciSozlesme.Id,
                SozlesmeId = altYukleniciSozlesme.SozlesmeId,
                TedarikciId = altYukleniciSozlesme.TedarikciId,
                TedarikciAd = altYukleniciSozlesme.Tedarikci?.Ad ?? "",
                SozlesmeNumarasi = altYukleniciSozlesme.SozlesmeNumarasi,
                SozlesmeKonusu = altYukleniciSozlesme.SozlesmeKonusu,
                SozlesmeBedeli = altYukleniciSozlesme.SozlesmeBedeli,
                SozlesmeImzaTarihi = altYukleniciSozlesme.SozlesmeImzaTarihi,
                SozlesmeBaslangicTarihi = altYukleniciSozlesme.SozlesmeBaslangicTarihi,
                SozlesmeBitisTarihi = altYukleniciSozlesme.SozlesmeBitisTarihi,
                EnumSozlesmeTuru = altYukleniciSozlesme.EnumSozlesmeTuru,
                EnumSozlesmeTuruAd = GetEnumDisplayName(altYukleniciSozlesme.EnumSozlesmeTuru),
                EnumSozlesmeImzaDurumu = altYukleniciSozlesme.EnumSozlesmeImzaDurumu,
                EnumSozlesmeImzaDurumuAd = GetEnumDisplayName(altYukleniciSozlesme.EnumSozlesmeImzaDurumu),
                EnumDovizTuru = altYukleniciSozlesme.EnumDovizTuru,
                EnumDovizTuruAd = GetEnumDisplayName(altYukleniciSozlesme.EnumDovizTuru),
                EnumOdemeSekli = altYukleniciSozlesme.EnumOdemeSekli,
                EnumOdemeSekliAd = GetEnumDisplayName(altYukleniciSozlesme.EnumOdemeSekli),
                IsinSuresiGun = altYukleniciSozlesme.IsinSuresiGun,
                YerTeslimTarihi = altYukleniciSozlesme.YerTeslimTarihi,
                AvansTutariYuzde = altYukleniciSozlesme.AvansTutariYuzde,
                AvansKesintisiYuzde = altYukleniciSozlesme.AvansKesintisiYuzde,
                EnumKesinTeminatTuru = altYukleniciSozlesme.EnumKesinTeminatTuru,
                EnumKesinTeminatTuruAd = GetEnumDisplayName(altYukleniciSozlesme.EnumKesinTeminatTuru),
                KesinTeminatTarihi = altYukleniciSozlesme.KesinTeminatTarihi,
                KesinTeminatTutari = altYukleniciSozlesme.KesinTeminatTutari,
                EnumAvansTeminatTuru = altYukleniciSozlesme.EnumAvansTeminatTuru,
                EnumAvansTeminatTuruAd = GetEnumDisplayName(altYukleniciSozlesme.EnumAvansTeminatTuru),
                AvansTeminatTarihi = altYukleniciSozlesme.AvansTeminatTarihi,
                Notlar = altYukleniciSozlesme.Notlar,
                IsAktif = altYukleniciSozlesme.IsAktif ?? true,
                EklemeTarih = altYukleniciSozlesme.EklemeTarih,
                Durum = altYukleniciSozlesme.Durum,
                AtananPozSayisi = altYukleniciSozlesme.AltYukleniciPozAtamas?.Count ?? 0,
                AnaSozlesmeNumarasi = altYukleniciSozlesme.Sozlesme?.SozlesmeNumarasi ?? "",
                ProjeAdi = altYukleniciSozlesme.Sozlesme?.Proje?.ProjeAdi ?? "",
                AnaSozlesmeKonusu = altYukleniciSozlesme.Sozlesme?.SozlesmeKonusu ?? "",
                ProjeIsverenUnvan = altYukleniciSozlesme.Sozlesme?.Proje?.Musteri?.Unvan ?? "",
                AtananPozlar = new List<AltYukleniciPozAtamaListVM>()
            };

            return detail;
        }

        public async Task<List<AltYukleniciPozAtama>> GetAltYukleniciPozAtamasByFilterAsync(AltYukleniciPozAtamaFilterModel filterModel, CancellationToken cancellationToken)
        {
            var query = _altYukleniciPozAtamaReadRepository.GetAll(false)
                .Include(a => a.PozMetraj)
                .Include(a => a.IsGrubu)
                .Where(a => a.AltYukleniciSozlesmeId == filterModel.AltYukleniciSozlesmeId && a.Durum == CommonStatus.Active);

            if (filterModel.IsGrubuId.HasValue && filterModel.IsGrubuId.Value > 0)
            {
                if (filterModel.IncludeChildGroups)
                {
                    var allChildren = await _isGrubuService.GetAllChildrenRecursiveAsync(filterModel.IsGrubuId.Value, cancellationToken);
                    var allIds = allChildren.Select(x => x.Id).ToList();
                    allIds.Add(filterModel.IsGrubuId.Value);

                    query = query.Where(a => a.IsGrubuId.HasValue && allIds.Contains(a.IsGrubuId.Value));
                }
                else
                {
                    query = query.Where(a => a.IsGrubuId == filterModel.IsGrubuId.Value);
                }
            }

            if (!string.IsNullOrWhiteSpace(filterModel.Mahal))
            {
                query = query.Where(a => a.PozMetraj.Mahal.ToLower().Contains(filterModel.Mahal.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(filterModel.Query))
            {
                var searchTerm = filterModel.Query.ToLower();
                query = query.Where(a =>
                    a.PozMetraj.PozNo.ToLower().Contains(searchTerm) ||
                    a.PozMetraj.ImalatinCinsi.ToLower().Contains(searchTerm) ||
                    (a.IsGrubu != null && a.IsGrubu.Ad.ToLower().Contains(searchTerm)));
            }

            return await query
                .OrderBy(a => a.IsGrubu != null ? a.IsGrubu.FullPath : "")
                .ThenBy(a => a.PozMetraj.PozNo)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<AltYukleniciIsGrubuSummaryVM>> GetAltYukleniciIsGrubuSummaryAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            var pozAtamasWithIsGrubu = await _altYukleniciPozAtamaReadRepository
                .GetWhere(a => a.AltYukleniciSozlesmeId == altYukleniciSozlesmeId &&
                              a.Durum == CommonStatus.Active &&
                              a.IsGrubuId.HasValue)
                .Include(a => a.IsGrubu)
                .ToListAsync(cancellationToken);

            var totalTutar = pozAtamasWithIsGrubu.Sum(a => a.ToplamTutar);

            var isGrubuGroups = pozAtamasWithIsGrubu
                .GroupBy(a => new { a.IsGrubuId, a.IsGrubu.Ad, a.IsGrubu.FullPath })
                .Select(g => new AltYukleniciIsGrubuSummaryVM
                {
                    IsGrubuId = g.Key.IsGrubuId ?? 0,
                    IsGrubuAd = g.Key.Ad ?? "",
                    IsGrubuFullPath = g.Key.FullPath ?? "",
                    PozSayisi = g.Count(),
                    ToplamTutar = g.Sum(a => a.ToplamTutar),
                    Yuzde = totalTutar > 0 ? (g.Sum(a => a.ToplamTutar) / totalTutar) * 100 : 0
                })
                .OrderBy(x => x.IsGrubuFullPath)
                .ToList();

            return isGrubuGroups;
        }

        public async Task<bool> BulkUpdateAltYukleniciPozAtamaIsGrubuAsync(List<long> pozAtamaIds, long? isGrubuId, CancellationToken cancellationToken)
        {
            try
            {
                var pozAtamalar = await _altYukleniciPozAtamaReadRepository
                    .GetWhere(a => pozAtamaIds.Contains(a.Id) && a.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                if (!pozAtamalar.Any())
                    return false;

                foreach (var pozAtama in pozAtamalar)
                {
                    pozAtama.IsGrubuId = isGrubuId;
                    pozAtama.GuncellemeTarih = DateTime.Now;
                    await _altYukleniciPozAtamaWriteRepository.UpdateAsync(pozAtama);
                }

                await _altYukleniciPozAtamaWriteRepository.SaveAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Private Helper Methods
        private async Task UpdateContractTotalAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken)
        {
            var totalAmount = await _altYukleniciPozAtamaReadRepository
                .GetWhere(a => a.AltYukleniciSozlesmeId == altYukleniciSozlesmeId && a.Durum == CommonStatus.Active)
                .SumAsync(a => a.ToplamTutar, cancellationToken);

            var altYukleniciSozlesme = await _altYukleniciSozlesmeReadRepository
                .GetWhere(a => a.Id == altYukleniciSozlesmeId)
                .FirstOrDefaultAsync(cancellationToken);

            if (altYukleniciSozlesme != null)
            {
                altYukleniciSozlesme.SozlesmeBedeli = totalAmount;
                altYukleniciSozlesme.GuncellemeTarih = DateTime.Now;

                await _altYukleniciSozlesmeWriteRepository.UpdateAsync(altYukleniciSozlesme);
                await _altYukleniciSozlesmeWriteRepository.SaveAsync();
            }
        }

        private string GenerateAltYukleniciHtmlReport(AltYukleniciSozlesme altYukleniciSozlesme, CultureInfo culture)
        {
            var isverenDetails = GetIsverenDetails(altYukleniciSozlesme);
            var altYukleniciDetails = GetAltYukleniciDetails(altYukleniciSozlesme);

            return $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <title>Alt Yüklenici Sözleşme Bilgileri - {altYukleniciSozlesme.SozlesmeNumarasi}</title>
                    <meta charset='utf-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <style>
                        * {{
                            margin: 0;
                            padding: 0;
                            box-sizing: border-box;
                        }}
                        
                        body {{ 
                            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; 
                            margin: 30px; 
                            font-size: 11px; 
                            color: #2c3e50;
                            line-height: 1.6;
                            background: #f8fafc;
                        }}
                        
                        .container {{
                            max-width: 800px;
                            margin: 0 auto;
                            background: white;
                            border-radius: 12px;
                            box-shadow: 0 10px 30px rgba(0,0,0,0.1);
                            overflow: hidden;
                        }}
                        
                        .header {{ 
                            background: linear-gradient(135deg, #e74c3c 0%, #c0392b 100%);
                            color: white;
                            padding: 30px 40px;
                            text-align: center;
                            position: relative;
                        }}
                        
                        .header h1 {{ 
                            font-size: 28px; 
                            font-weight: 700;
                            margin-bottom: 8px;
                        }}
                        
                        .header .subtitle {{
                            font-size: 14px;
                            opacity: 0.9;
                        }}
                        
                        .content-wrapper {{
                            padding: 40px;
                        }}
                        
                        .info-section {{
                            margin-bottom: 25px;
                        }}
                        
                        .section-title {{
                            font-size: 16px;
                            font-weight: 700;
                            color: #2d3748;
                            margin-bottom: 15px;
                            padding-bottom: 8px;
                            border-bottom: 2px solid #e2e8f0;
                            display: flex;
                            align-items: center;
                        }}
                        
                        .section-title::before {{
                            content: '';
                            width: 4px;
                            height: 20px;
                            background: linear-gradient(135deg, #e74c3c, #c0392b);
                            margin-right: 12px;
                            border-radius: 2px;
                        }}
                        
                        .info-row {{ 
                            display: flex;
                            margin-bottom: 12px;
                            align-items: flex-start;
                            border-radius: 6px;
                            padding: 8px;
                            transition: background-color 0.2s ease;
                        }}
                        
                        .info-row:hover {{
                            background-color: #f7fafc;
                        }}
                        
                        .label {{ 
                            font-weight: 600; 
                            min-width: 280px;
                            color: #4a5568;
                            margin-right: 15px;
                            display: flex;
                            align-items: center;
                        }}
                        
                        .label::after {{
                            content: ':';
                            margin-left: 4px;
                        }}
                        
                        .value {{ 
                            color: #1a202c;
                            flex: 1;
                            word-break: break-word;
                        }}
                        
                        .value.highlight {{ 
                            font-weight: 600; 
                            color: #c53030;
                            background: linear-gradient(135deg, #fed7d7, #feb2b2);
                            padding: 4px 8px;
                            border-radius: 4px;
                        }}
                        
                        .value.currency {{ 
                            font-weight: 700; 
                            color: #22543d;
                            font-size: 12px;
                        }}
                        
                        .value.date {{ 
                            color: #744210;
                            font-weight: 500;
                        }}
                        
                        .value.percentage {{ 
                            color: #97266d;
                            font-weight: 500;
                        }}
                        
                        .separator {{ 
                            height: 1px;
                            background: linear-gradient(90deg, transparent, #e2e8f0, transparent);
                            margin: 20px 0;
                        }}
                        
                        .footer {{ 
                            background: #f8fafc;
                            padding: 20px 40px;
                            border-top: 1px solid #e2e8f0;
                            display: flex;
                            justify-content: space-between;
                            align-items: center;
                            font-size: 10px;
                            color: #718096;
                        }}
                        
                        .footer-item {{
                            display: flex;
                            align-items: center;
                            gap: 6px;
                        }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>ALT YÜKLENİCİ SÖZLEŞME BİLGİLERİ</h1>
                            <div class='subtitle'>Alt Yüklenici Sözleşme Raporu - {altYukleniciSozlesme.SozlesmeNumarasi}</div>
                        </div>
                        
                        <div class='content-wrapper'>
                            <div class='info-section'>
                                <div class='section-title'>Temel Bilgiler</div>
                                
                                <div class='info-row'>
                                    <div class='label'>ALT YÜKLENİCİ SÖZLEŞME NO</div>
                                    <div class='value highlight'>{altYukleniciSozlesme.SozlesmeNumarasi}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>ANA SÖZLEŞME NO</div>
                                    <div class='value'>{altYukleniciSozlesme.Sozlesme?.SozlesmeNumarasi ?? ""}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>İŞVEREN (Ana Yüklenici)</div>
                                    <div class='value'>{altYukleniciSozlesme.Sozlesme?.Sirket?.Ad ?? ""}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>İŞVEREN BİLGİLERİ</div>
                                    <div class='value'>{isverenDetails}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>ALT YÜKLENİCİ</div>
                                    <div class='value'>{altYukleniciSozlesme.Tedarikci?.Ad ?? ""}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>ALT YÜKLENİCİ BİLGİLERİ</div>
                                    <div class='value'>{altYukleniciDetails}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>SÖZLEŞMENİN KONUSU</div>
                                    <div class='value'>{altYukleniciSozlesme.SozlesmeKonusu}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>SÖZLEŞMENİN CİNSİ</div>
                                    <div class='value'>{GetEnumDisplayName(altYukleniciSozlesme.EnumSozlesmeTuru)}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>ÖDEME ŞEKLİ</div>
                                    <div class='value'>{GetEnumDisplayName(altYukleniciSozlesme.EnumOdemeSekli)}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>PROJE ADI</div>
                                    <div class='value'>{altYukleniciSozlesme.Sozlesme?.Proje?.ProjeAdi ?? ""}</div>
                                </div>
                            </div>
                            
                            <div class='separator'></div>
                            
                            <div class='info-section'>
                                <div class='section-title'>Tarih Bilgileri</div>
                                
                                <div class='info-row'>
                                    <div class='label'>SÖZLEŞME İMZA TARİHİ</div>
                                    <div class='value date'>{altYukleniciSozlesme.SozlesmeImzaTarihi.ToString("dd.MM.yyyy", culture)}</div>
                                </div>
                                
                                {(altYukleniciSozlesme.YerTeslimTarihi.HasValue ? $@"
                                <div class='info-row'>
                                    <div class='label'>YER TESLİM TARİHİ</div>
                                    <div class='value date'>{altYukleniciSozlesme.YerTeslimTarihi.Value.ToString("dd.MM.yyyy", culture)}</div>
                                </div>" : "")}
                                
                                <div class='info-row'>
                                    <div class='label'>İŞİN SÜRESİ</div>
                                    <div class='value'>{altYukleniciSozlesme.IsinSuresiGun} gün</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>İŞİN BİTİŞ TARİHİ</div>
                                    <div class='value date'>{altYukleniciSozlesme.SozlesmeBitisTarihi.ToString("dd.MM.yyyy", culture)}</div>
                                </div>
                            </div>
                            
                            <div class='separator'></div>
                            
                            <div class='info-section'>
                                <div class='section-title'>Finansal Bilgiler</div>
                                
                                <div class='info-row'>
                                    <div class='label'>SÖZLEŞME BEDELİ</div>
                                    <div class='value currency highlight'>{altYukleniciSozlesme.SozlesmeBedeli.ToString("N2", culture)} {GetCurrencySymbol(altYukleniciSozlesme.EnumDovizTuru)}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>AVANS TUTARI</div>
                                    <div class='value percentage'>{altYukleniciSozlesme.AvansTutariYuzde.ToString("N2", culture)}% ({altYukleniciSozlesme.AvansTutari.ToString("N2", culture)} {GetCurrencySymbol(altYukleniciSozlesme.EnumDovizTuru)})</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>AVANS KESİNTİSİ</div>
                                    <div class='value percentage'>{altYukleniciSozlesme.AvansKesintisiYuzde.ToString("N2", culture)}% ({altYukleniciSozlesme.AvansKesintisi.ToString("N2", culture)} {GetCurrencySymbol(altYukleniciSozlesme.EnumDovizTuru)})</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>NET ÖDENECEK TUTAR</div>
                                    <div class='value currency highlight'>{(altYukleniciSozlesme.SozlesmeBedeli - altYukleniciSozlesme.AvansKesintisi).ToString("N2", culture)} {GetCurrencySymbol(altYukleniciSozlesme.EnumDovizTuru)}</div>
                                </div>
                            </div>
                            
                            <div class='separator'></div>
                            
                            <div class='info-section'>
                                <div class='section-title'>Teminat Bilgileri</div>
                                
                                <div class='info-row'>
                                    <div class='label'>KESİN TEMİNAT TÜRÜ</div>
                                    <div class='value'>{GetEnumDisplayName(altYukleniciSozlesme.EnumKesinTeminatTuru)}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>KESİN TEMİNAT TUTARI</div>
                                    <div class='value currency highlight'>{altYukleniciSozlesme.KesinTeminatTutari.ToString("N2", culture)} {GetCurrencySymbol(altYukleniciSozlesme.EnumDovizTuru)}</div>
                                </div>
                                
                                {(altYukleniciSozlesme.KesinTeminatTarihi.HasValue ? $@"
                                <div class='info-row'>
                                    <div class='label'>KESİN TEMİNAT TARİHİ</div>
                                    <div class='value date'>{altYukleniciSozlesme.KesinTeminatTarihi.Value.ToString("dd.MM.yyyy", culture)}</div>
                                </div>" : "")}
                                
                                {(altYukleniciSozlesme.AvansTeminatTarihi.HasValue ? $@"
                                <div class='info-row'>
                                    <div class='label'>AVANS TEMİNAT TÜRÜ</div>
                                    <div class='value'>{GetEnumDisplayName(altYukleniciSozlesme.EnumAvansTeminatTuru)}</div>
                                </div>
                                <div class='info-row'>
                                    <div class='label'>AVANS TEMİNAT TARİHİ</div>
                                    <div class='value date'>{altYukleniciSozlesme.AvansTeminatTarihi.Value.ToString("dd.MM.yyyy", culture)}</div>
                                </div>" : "")}
                            </div>
                            
                            {(string.IsNullOrWhiteSpace(altYukleniciSozlesme.Notlar) ? "" : $@"
                            <div class='separator'></div>
                            <div class='info-section'>
                                <div class='section-title'>Notlar</div>
                                <div class='info-row'>
                                    <div class='label'>NOTLAR</div>
                                    <div class='value'>{altYukleniciSozlesme.Notlar}</div>
                                </div>
                            </div>")}
                        </div>
                        
                        <div class='footer'>
                            <div class='footer-item'>
                                📅 Rapor Tarihi: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", culture)}
                            </div>
                            <div class='footer-item'>
                                🏗️ Ana Sözleşme: {altYukleniciSozlesme.Sozlesme?.SozlesmeNumarasi ?? ""}
                            </div>
                        </div>
                    </div>
                </body>
                </html>
            ";
        }

        private string GetIsverenDetails(AltYukleniciSozlesme altYukleniciSozlesme)
        {
            if (altYukleniciSozlesme.Sozlesme?.Sirket == null)
                return "";

            var details = new List<string>();

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Sozlesme.Sirket.Adres))
                details.Add($"Adres: {altYukleniciSozlesme.Sozlesme.Sirket.Adres}");

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Sozlesme.Sirket.Telefon))
                details.Add($"Telefon: {altYukleniciSozlesme.Sozlesme.Sirket.Telefon}");

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Sozlesme.Sirket.Email))
                details.Add($"E-posta: {altYukleniciSozlesme.Sozlesme.Sirket.Email}");

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Sozlesme.Sirket.VergiNo))
                details.Add($"Vergi No: {altYukleniciSozlesme.Sozlesme.Sirket.VergiNo}");

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Sozlesme.Sirket.VergiDaire))
                details.Add($"Vergi Dairesi: {altYukleniciSozlesme.Sozlesme.Sirket.VergiDaire}");

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Sozlesme.Sirket.MersisNo))
                details.Add($"MERSİS No: {altYukleniciSozlesme.Sozlesme.Sirket.MersisNo}");

            return string.Join(" | ", details);
        }

        private string GetAltYukleniciDetails(AltYukleniciSozlesme altYukleniciSozlesme)
        {
            if (altYukleniciSozlesme.Tedarikci == null)
                return "";

            var details = new List<string>();

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Tedarikci.Unvan))
                details.Add($"Ünvan: {altYukleniciSozlesme.Tedarikci.Unvan}");

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Tedarikci.Adres))
                details.Add($"Adres: {altYukleniciSozlesme.Tedarikci.Adres}");

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Tedarikci.Telefon))
                details.Add($"Telefon: {altYukleniciSozlesme.Tedarikci.Telefon}");

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Tedarikci.Email))
                details.Add($"E-posta: {altYukleniciSozlesme.Tedarikci.Email}");

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Tedarikci.VergiNumara))
                details.Add($"Vergi No: {altYukleniciSozlesme.Tedarikci.VergiNumara}");

            if (!string.IsNullOrWhiteSpace(altYukleniciSozlesme.Tedarikci.VergiDaire))
                details.Add($"Vergi Dairesi: {altYukleniciSozlesme.Tedarikci.VergiDaire}");

            return string.Join(" | ", details);
        }

        private string GetEnumDisplayName(Enum enumValue)
        {
            var field = enumValue.GetType().GetField(enumValue.ToString());
            var attribute = field?.GetCustomAttributes(typeof(DisplayAttribute), false)
                .FirstOrDefault() as DisplayAttribute;
            return attribute?.Name ?? enumValue.ToString();
        }

        private string GetCurrencySymbol(EnumDovizTuru dovizTuru)
        {
            return dovizTuru switch
            {
                EnumDovizTuru.USD => "USD",
                EnumDovizTuru.EUR => "EUR",
                EnumDovizTuru.GBP => "GBP",
                EnumDovizTuru.TRY => "TRY",
                _ => "TRY"
            };
        }
    }
}