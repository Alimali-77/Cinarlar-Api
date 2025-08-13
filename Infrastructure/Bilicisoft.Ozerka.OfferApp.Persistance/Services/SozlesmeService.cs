// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Services\SozlesmeService.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Dokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Projes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SozlesmeDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Bilicisoft.Ozerka.OfferApp.Persistance.Services.PdfComponents;
using System.ComponentModel.DataAnnotations;
using Bilicisoft.Ozerka.OfferApp.Persistance.Services.WordDocumentGenerators;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class SozlesmeService : ISozlesmeService
    {
        private readonly ISozlesmeReadRepository _sozlesmeReadRepository;
        private readonly ISozlesmeWriteRepository _sozlesmeWriteRepository;
        private readonly ISozlesmeDokumanReadRepository _sozlesmeDokumanReadRepository;
        private readonly ISozlesmeDokumanWriteRepository _sozlesmeDokumanWriteRepository;
        private readonly IDokumanWriteRepository _dokumanWriteRepository;
        private readonly IProjeReadRepository _projeReadRepository;
        private readonly ISirketReadRepository _sirketReadRepository;
        private readonly CompleteSozlesmeWordGenerator _completeWordGenerator;

        public SozlesmeService(
            ISozlesmeReadRepository sozlesmeReadRepository,
            ISozlesmeWriteRepository sozlesmeWriteRepository,
            ISozlesmeDokumanReadRepository sozlesmeDokumanReadRepository,
            ISozlesmeDokumanWriteRepository sozlesmeDokumanWriteRepository,
            IDokumanWriteRepository dokumanWriteRepository,
            IProjeReadRepository projeReadRepository,
            ISirketReadRepository sirketReadRepository)
        {
            _sozlesmeReadRepository = sozlesmeReadRepository;
            _sozlesmeWriteRepository = sozlesmeWriteRepository;
            _sozlesmeDokumanReadRepository = sozlesmeDokumanReadRepository;
            _sozlesmeDokumanWriteRepository = sozlesmeDokumanWriteRepository;
            _dokumanWriteRepository = dokumanWriteRepository;
            _projeReadRepository = projeReadRepository;
            _sirketReadRepository = sirketReadRepository;
            _completeWordGenerator = new CompleteSozlesmeWordGenerator();

            // Configure QuestPDF License
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<(int totalCount, List<Sozlesme> datas)> GetFilterAsync(
            int page, int size, long? projeId, string query, long? sirketId, long? taserconId,
            CancellationToken cancellationToken)
        {
            var filteredQuery = _sozlesmeReadRepository.GetAll(false)
                .Include(s => s.Proje)
                .ThenInclude(p => p.Musteri)
                .Include(s => s.Sirket) // UPDATED: Always include Sirket since it's required
                .Where(s => s.Durum == CommonStatus.Active);

            if (projeId.HasValue && projeId.Value > 0)
            {
                filteredQuery = filteredQuery.Where(s => s.ProjeId == projeId.Value);
            }

            if (sirketId.HasValue && sirketId.Value > 0)
            {
                filteredQuery = filteredQuery.Where(s => s.SirketId == sirketId.Value);
            }

            if (taserconId.HasValue && taserconId.Value > 0)
            {
                filteredQuery = filteredQuery.Where(s => s.AltYukleniciSozlesmes
                    .Any(a => a.TedarikciId == taserconId.Value && a.Durum == CommonStatus.Active));
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                query = query.ToLower();
                filteredQuery = filteredQuery.Where(s =>
                    s.SozlesmeNumarasi.ToLower().Contains(query) ||
                    s.SozlesmeKonusu.ToLower().Contains(query) ||
                    s.Proje.ProjeAdi.ToLower().Contains(query) ||
                    s.Proje.Musteri.Unvan.ToLower().Contains(query) ||
                    s.Sirket.Ad.ToLower().Contains(query) || // UPDATED: Always available
                    s.IsverenTemsilcisi.ToLower().Contains(query) ||
                    s.Sirket.VergiNo.ToLower().Contains(query) ||
                    s.Sirket.MersisNo.ToLower().Contains(query));
            }

            var totalCount = await filteredQuery.CountAsync(cancellationToken);
            var datas = await filteredQuery
                .OrderByDescending(s => s.EklemeTarih)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return (totalCount, datas);
        }

        public async Task<Sozlesme> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            var sozlesme = await _sozlesmeReadRepository.GetWhere(s => s.Id == id)
                .Include(s => s.Proje)
                .ThenInclude(p => p.Musteri)
                .Include(s => s.Sirket) // UPDATED: Always include Sirket
                .Include(s => s.SozlesmeDokumans)
                .ThenInclude(d => d.Dokuman)
                .Include(s => s.AltYukleniciSozlesmes)
                .ThenInclude(a => a.Tedarikci)
                .FirstOrDefaultAsync(cancellationToken);

            return sozlesme;
        }

        public async Task<(bool result, long id)> CreateAsync(Sozlesme model, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine($"Creating sozlesme for ProjeId: {model.ProjeId}, SirketId: {model.SirketId}");

                // Validate that the project exists
                var proje = await _projeReadRepository.GetWhere(p => p.Id == model.ProjeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null)
                {
                    Console.WriteLine($"Project not found for ID: {model.ProjeId}");
                    return (false, 0);
                }

                // Check if the project is approved
                if (proje.EnumProjeDurum != EnumProjeDurum.Onaylandi)
                {
                    Console.WriteLine($"Project not approved. Status: {proje.EnumProjeDurum}");
                    return (false, 0);
                }

                // UPDATED: Validate that the sirket exists (REQUIRED)
                if (!model.SirketId.HasValue || model.SirketId.Value <= 0)
                {
                    Console.WriteLine("SirketId is required for contract");
                    return (false, 0);
                }

                var sirket = await _sirketReadRepository.GetWhere(s => s.Id == model.SirketId.Value && s.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (sirket == null)
                {
                    Console.WriteLine($"Company not found for ID: {model.SirketId}");
                    return (false, 0);
                }

                // Check sözleşme numarası uniqueness
                if (!await CheckSozlesmeNumarasiUniqueAsync(model.SozlesmeNumarasi, null, cancellationToken))
                {
                    Console.WriteLine($"Contract number not unique: {model.SozlesmeNumarasi}");
                    return (false, 0);
                }

                // Validate dates
                if (!await ValidateContractDatesAsync(
                    model.SozlesmeImzaTarihi,
                    model.YerTeslimTarihi,
                    model.SozlesmeBaslangicTarihi,
                    model.SozlesmeBitisTarihi,
                    model.IsinSuresiGun))
                {
                    Console.WriteLine("Date validation failed");
                }

                // UPDATED: Validate financial data with percentages
                if (!await ValidateFinancialDataAsync(
                    model.SozlesmeBedeli,
                    model.AvansTutariYuzde,
                    model.AvansKesintisiYuzde,
                    model.IhzaratMiktariYuzde,
                    model.NakitTeminatYuzde,
                    model.DamgaVergisiYuzde,
                    model.KDVTevkifatiYuzde,
                    model.StopajYuzde))
                {
                    Console.WriteLine("Financial validation failed");
                }

                // Auto-calculate work duration if not provided or invalid
                if (model.IsinSuresiGun <= 0)
                {
                    model.IsinSuresiGun = Math.Max(1, (model.SozlesmeBitisTarihi - model.SozlesmeBaslangicTarihi).Days);
                }

                // Set default values for required fields
                model.Durum = CommonStatus.Active;
                model.EklemeTarih = DateTime.Now;
                model.IsAktif = model.IsAktif ?? true;

                // Ensure numeric fields have valid values
                model.ZeyilnameDahilToplamSozlesmeBedeli = Math.Max(0, model.ZeyilnameDahilToplamSozlesmeBedeli);
                model.SozlesmeBedeli = Math.Max(0.01m, model.SozlesmeBedeli);
                model.HakedisOdemeDovizKuru = Math.Max(0.0001m, model.HakedisOdemeDovizKuru);

                // UPDATED: Ensure percentage fields are within valid range
                model.AvansTutariYuzde = Math.Max(0, Math.Min(100, model.AvansTutariYuzde));
                model.AvansKesintisiYuzde = Math.Max(0, Math.Min(100, model.AvansKesintisiYuzde));
                model.IhzaratMiktariYuzde = Math.Max(0, Math.Min(100, model.IhzaratMiktariYuzde));
                model.NakitTeminatYuzde = Math.Max(0, Math.Min(100, model.NakitTeminatYuzde));
                model.DamgaVergisiYuzde = Math.Max(0, Math.Min(100, model.DamgaVergisiYuzde));
                model.KDVTevkifatiYuzde = Math.Max(0, Math.Min(100, model.KDVTevkifatiYuzde));
                model.StopajYuzde = Math.Max(0, Math.Min(100, model.StopajYuzde));

                // Ensure non-negative values
                model.KesinTeminatTutari = Math.Max(0, model.KesinTeminatTutari);
                model.AvansTeminatMektubuMiktari = Math.Max(0, model.AvansTeminatMektubuMiktari);
                model.KesinTeminatMektubuMiktari = Math.Max(0, model.KesinTeminatMektubuMiktari);

                // Ensure day fields are within valid range
                model.AvansTeminatMektubuSuresiGun = Math.Max(0, Math.Min(3650, model.AvansTeminatMektubuSuresiGun));
                model.KesinTeminatMektubuSuresiGun = Math.Max(0, Math.Min(3650, model.KesinTeminatMektubuSuresiGun));
                model.KesinKabulSuresiGun = Math.Max(0, Math.Min(3650, model.KesinKabulSuresiGun));

                // Ensure string fields are not null
                model.SozlesmeNumarasi = model.SozlesmeNumarasi ?? "";
                model.SozlesmeKonusu = model.SozlesmeKonusu ?? "";
                model.IsverenTemsilcisi = model.IsverenTemsilcisi ?? "";
                model.IsverenTemsilcisiTelefon = model.IsverenTemsilcisiTelefon ?? "";
                model.Notlar = model.Notlar ?? "";

                Console.WriteLine($"Attempting to save sozlesme: {model.SozlesmeNumarasi}");

                (bool result, Sozlesme entity) = await _sozlesmeWriteRepository.InsertAsync(model, cancellationToken);

                if (result)
                {
                    await _sozlesmeWriteRepository.SaveAsync();
                    Console.WriteLine($"Sozlesme saved successfully with ID: {entity.Id}");
                    return (true, entity.Id);
                }

                Console.WriteLine("Failed to insert sozlesme");
                return (false, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception in CreateAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        public async Task<bool> ValidateContractDatesAsync(DateTime sozlesmeImzaTarihi, DateTime? yerTeslimTarihi, DateTime sozlesmeBaslangicTarihi, DateTime sozlesmeBitisTarihi, int isinSuresiGun)
        {
            // Start date should be before end date
            if (sozlesmeBaslangicTarihi >= sozlesmeBitisTarihi)
                return false;

            // Work duration should be positive if provided
            if (isinSuresiGun < 0)
                return false;

            return true;
        }

        // UPDATED: Include percentage validation - FIXED SIGNATURE
        public async Task<bool> ValidateFinancialDataAsync(decimal sozlesmeBedeli, decimal avansTutariYuzde, decimal avansKesintisiYuzde, decimal ihzaratMiktariYuzde, decimal nakitTeminatYuzde, decimal damgaVergisiYuzde, decimal kdvTevkifatiYuzde, decimal stopajYuzde)
        {
            // Contract amount should be positive
            if (sozlesmeBedeli <= 0)
                return false;

            // Percentages should be within valid range (0-100)
            if (avansTutariYuzde < 0 || avansTutariYuzde > 100)
                return false;

            if (avansKesintisiYuzde < 0 || avansKesintisiYuzde > 100)
                return false;

            if (ihzaratMiktariYuzde < 0 || ihzaratMiktariYuzde > 100)
                return false;

            if (nakitTeminatYuzde < 0 || nakitTeminatYuzde > 100)
                return false;

            if (damgaVergisiYuzde < 0 || damgaVergisiYuzde > 100)
                return false;

            if (kdvTevkifatiYuzde < 0 || kdvTevkifatiYuzde > 100)
                return false;

            if (stopajYuzde < 0 || stopajYuzde > 100)
                return false;

            return true;
        }

        public async Task<bool> UpdateAsync(Sozlesme model, CancellationToken cancellationToken)
        {
            var existingSozlesme = await _sozlesmeReadRepository.GetWhere(s => s.Id == model.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingSozlesme == null)
                return false;

            // UPDATED: Validate that the sirket exists (REQUIRED)
            if (!model.SirketId.HasValue || model.SirketId.Value <= 0)
                return false;

            var sirket = await _sirketReadRepository.GetWhere(s => s.Id == model.SirketId.Value && s.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (sirket == null)
                return false;

            // Check sözleşme numarası uniqueness (excluding current record)
            if (!await CheckSozlesmeNumarasiUniqueAsync(model.SozlesmeNumarasi, model.Id, cancellationToken))
                return false;

            // Validate dates
            if (!await ValidateContractDatesAsync(
                model.SozlesmeImzaTarihi,
                model.YerTeslimTarihi,
                model.SozlesmeBaslangicTarihi,
                model.SozlesmeBitisTarihi,
                model.IsinSuresiGun))
                return false;

            // UPDATED: Validate financial data with percentages
            if (!await ValidateFinancialDataAsync(
                model.SozlesmeBedeli,
                model.AvansTutariYuzde,
                model.AvansKesintisiYuzde,
                model.IhzaratMiktariYuzde,
                model.NakitTeminatYuzde,
                model.DamgaVergisiYuzde,
                model.KDVTevkifatiYuzde,
                model.StopajYuzde))
                return false;

            // Update all fields
            existingSozlesme.SirketId = model.SirketId;
            existingSozlesme.SozlesmeNumarasi = model.SozlesmeNumarasi;
            existingSozlesme.SozlesmeKonusu = model.SozlesmeKonusu;
            existingSozlesme.ZeyilnameDahilToplamSozlesmeBedeli = model.ZeyilnameDahilToplamSozlesmeBedeli;
            existingSozlesme.SozlesmeTalepTarihi = model.SozlesmeTalepTarihi;
            existingSozlesme.SozlesmeImzaTarihi = model.SozlesmeImzaTarihi;
            existingSozlesme.SozlesmeBaslangicTarihi = model.SozlesmeBaslangicTarihi;
            existingSozlesme.SozlesmeBitisTarihi = model.SozlesmeBitisTarihi;
            existingSozlesme.EnumSozlesmeTuru = model.EnumSozlesmeTuru;
            existingSozlesme.EnumSozlesmeImzaDurumu = model.EnumSozlesmeImzaDurumu;
            existingSozlesme.EnumOdemeSekli = model.EnumOdemeSekli;
            existingSozlesme.SozlesmeBedeli = model.SozlesmeBedeli;

            // UPDATED: Percentage fields
            existingSozlesme.DamgaVergisiYuzde = model.DamgaVergisiYuzde;
            existingSozlesme.KDVTevkifatiYuzde = model.KDVTevkifatiYuzde;
            existingSozlesme.StopajYuzde = model.StopajYuzde;

            existingSozlesme.EnumAvansTeminatTuru = model.EnumAvansTeminatTuru;
            existingSozlesme.AvansTeminatTarihi = model.AvansTeminatTarihi;
            existingSozlesme.EnumKesinTeminatTuru = model.EnumKesinTeminatTuru;
            existingSozlesme.KesinTeminatTarihi = model.KesinTeminatTarihi;
            existingSozlesme.KesinTeminatTutari = model.KesinTeminatTutari;
            existingSozlesme.IsAktif = model.IsAktif;

            // Update contract details
            existingSozlesme.IsverenTemsilcisi = model.IsverenTemsilcisi;
            existingSozlesme.IsverenTemsilcisiTelefon = model.IsverenTemsilcisiTelefon;
            existingSozlesme.YerTeslimTarihi = model.YerTeslimTarihi;
            existingSozlesme.IsinSuresiGun = model.IsinSuresiGun == 0 ?
                (model.SozlesmeBitisTarihi - model.SozlesmeBaslangicTarihi).Days : model.IsinSuresiGun;
            existingSozlesme.HakedisOdemeDovizKuru = model.HakedisOdemeDovizKuru;
            existingSozlesme.AvansTutariYuzde = model.AvansTutariYuzde;
            existingSozlesme.AvansKesintisiYuzde = model.AvansKesintisiYuzde;
            existingSozlesme.IhzaratMiktariYuzde = model.IhzaratMiktariYuzde;
            existingSozlesme.AvansTeminatMektubuMiktari = model.AvansTeminatMektubuMiktari;
            existingSozlesme.AvansTeminatMektubuSuresiGun = model.AvansTeminatMektubuSuresiGun;
            existingSozlesme.KesinTeminatMektubuMiktari = model.KesinTeminatMektubuMiktari;
            existingSozlesme.KesinTeminatMektubuSuresiGun = model.KesinTeminatMektubuSuresiGun;
            existingSozlesme.NakitTeminatYuzde = model.NakitTeminatYuzde;
            existingSozlesme.KesinKabulSuresiGun = model.KesinKabulSuresiGun;
            existingSozlesme.EnumDovizTuru = model.EnumDovizTuru;
            existingSozlesme.Notlar = model.Notlar;

            existingSozlesme.GuncellemeTarih = DateTime.Now;

            bool result = await _sozlesmeWriteRepository.UpdateAsync(existingSozlesme);

            if (result)
                await _sozlesmeWriteRepository.SaveAsync();

            return result;
        }

        public async Task<bool> CheckSozlesmeNumarasiUniqueAsync(string sozlesmeNumarasi, long? excludeId, CancellationToken cancellationToken)
        {
            var query = _sozlesmeReadRepository.GetWhere(s => s.SozlesmeNumarasi == sozlesmeNumarasi && s.Durum == CommonStatus.Active);

            if (excludeId.HasValue)
            {
                query = query.Where(s => s.Id != excludeId.Value);
            }

            return !await query.AnyAsync(cancellationToken);
        }

        public async Task<List<SozlesmeDokuman>> GetSozlesmeDokumansAsync(long sozlesmeId, CancellationToken cancellationToken)
        {
            var sozlesmeDokumans = await _sozlesmeDokumanReadRepository
                .GetWhere(d => d.SozlesmeId == sozlesmeId && d.Durum == CommonStatus.Active)
                .Include(d => d.Dokuman)
                .OrderByDescending(d => d.EklemeTarih)
                .ToListAsync(cancellationToken);

            return sozlesmeDokumans;
        }

        public async Task<(bool result, long id)> UploadSozlesmeDokumanAsync(
            long sozlesmeId, IFormFile file, EnumSozlesmeDokumanTuru dokumanTuru,
            CancellationToken cancellationToken)
        {
            // Check if sozlesme exists
            var sozlesme = await _sozlesmeReadRepository.GetWhere(s => s.Id == sozlesmeId)
                .FirstOrDefaultAsync(cancellationToken);

            if (sozlesme == null)
                return (false, 0);

            // Validate file
            if (file == null || file.Length == 0)
                return (false, 0);

            // Check file size (max 10MB)
            if (file.Length > 10 * 1024 * 1024)
                return (false, 0);

            // Read file content
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream, cancellationToken);
            byte[] fileData = memoryStream.ToArray();

            // Create dokuman
            var dokuman = new Dokuman
            {
                Ad = file.FileName,
                Type = file.ContentType,
                Base64String = Convert.ToBase64String(fileData),
                Durum = CommonStatus.Active,
                EklemeTarih = DateTime.Now
            };

            (bool dokumanResult, Dokuman dokumanEntity) = await _dokumanWriteRepository.InsertAsync(dokuman, cancellationToken);

            if (!dokumanResult)
                return (false, 0);

            await _dokumanWriteRepository.SaveAsync();

            // Create sozlesme dokuman
            var sozlesmeDokuman = new SozlesmeDokuman
            {
                SozlesmeId = sozlesmeId,
                DokumanId = dokumanEntity.Id,
                EnumSozlesmeDokumanTuru = dokumanTuru,
                Durum = CommonStatus.Active,
                EklemeTarih = DateTime.Now
            };

            (bool sozlesmeDokumanResult, SozlesmeDokuman sozlesmeDokumanEntity) =
                await _sozlesmeDokumanWriteRepository.InsertAsync(sozlesmeDokuman, cancellationToken);

            if (sozlesmeDokumanResult)
            {
                await _sozlesmeDokumanWriteRepository.SaveAsync();
                return (true, sozlesmeDokumanEntity.Id);
            }

            return (false, 0);
        }

        public async Task<bool> DeleteSozlesmeDokumanAsync(long id, CancellationToken cancellationToken)
        {
            var sozlesmeDokuman = await _sozlesmeDokumanReadRepository.GetWhere(d => d.Id == id)
                .FirstOrDefaultAsync(cancellationToken);

            if (sozlesmeDokuman == null)
                return false;

            sozlesmeDokuman.Durum = CommonStatus.Deactive;
            sozlesmeDokuman.GuncellemeTarih = DateTime.Now;

            bool result = await _sozlesmeDokumanWriteRepository.UpdateAsync(sozlesmeDokuman);

            if (result)
                await _sozlesmeDokumanWriteRepository.SaveAsync();

            return result;
        }

        public async Task<byte[]> GenerateSozlesmeKapakAsync(long sozlesmeId, CancellationToken cancellationToken)
        {
            var sozlesme = await _sozlesmeReadRepository.GetWhere(s => s.Id == sozlesmeId)
                .Include(s => s.Proje)
                .ThenInclude(p => p.Musteri)
                .Include(s => s.Sirket) // UPDATED: Always include Sirket
                .FirstOrDefaultAsync(cancellationToken);

            if (sozlesme == null)
                return null;

            var culture = new CultureInfo("tr-TR");

            // Generate comprehensive contract information report
            string kapakHtml = GenerateHtmlReport(sozlesme, culture);

            // Convert HTML to bytes
            byte[] kapakBytes = Encoding.UTF8.GetBytes(kapakHtml);

            return kapakBytes;
        }

        public async Task<byte[]> GenerateCompactSozlesmePdfAsync(long sozlesmeId, CancellationToken cancellationToken)
        {
            var sozlesme = await _sozlesmeReadRepository.GetWhere(s => s.Id == sozlesmeId)
                .Include(s => s.Proje)
                .ThenInclude(p => p.Musteri)
                .Include(s => s.Sirket) // UPDATED: Always include Sirket
                .FirstOrDefaultAsync(cancellationToken);

            if (sozlesme == null)
                return null;

            var culture = new CultureInfo("tr-TR");

            try
            {
                // Generate single-page PDF using QuestPDF with the new compact document
                var document = new CompactSozlesmeReportDocument(sozlesme, culture);
                return document.GeneratePdf();
            }
            catch (Exception ex)
            {
                // Fallback to basic PDF generation if QuestPDF fails
                throw new Exception($"PDF oluşturma hatası: {ex.Message}", ex);
            }
        }

        public async Task<byte[]> GenerateModernSozlesmePdfAsync(long sozlesmeId, CancellationToken cancellationToken)
        {
            return await GenerateCompactSozlesmePdfAsync(sozlesmeId, cancellationToken);
        }

        public async Task<SozlesmeBilgileriRaporuVM> GetSozlesmeBilgileriRaporuAsync(long sozlesmeId, CancellationToken cancellationToken)
        {
            var sozlesme = await GetByIdAsync(sozlesmeId, cancellationToken);
            if (sozlesme == null) return null;

            var culture = new CultureInfo("tr-TR");

            return new SozlesmeBilgileriRaporuVM
            {
                SozlesmeNo = sozlesme.SozlesmeNumarasi,
                Isveren = sozlesme.Proje?.Musteri?.Unvan ?? "",
                Yuklenici = sozlesme.YukleniciUnvan, // UPDATED: Use calculated property
                YukleniciBilgileri = GetContractorDetails(sozlesme), // UPDATED: Use helper method
                SozlesmeninKonusu = sozlesme.SozlesmeKonusu,
                SozlesmeninCinsi = GetEnumDisplayName(sozlesme.EnumSozlesmeTuru),
                IsverenTemsilcisiVeTelefon = $"{sozlesme.IsverenTemsilcisi} - {sozlesme.IsverenTemsilcisiTelefon}",
                SozlesmeImzaTarihi = sozlesme.SozlesmeImzaTarihi.ToString("dd/MM/yyyy", culture),
                YerTeslimTarihi = sozlesme.YerTeslimTarihi?.ToString("dd/MM/yyyy", culture) ?? "-",
                IsinSuresi = $"{sozlesme.IsinSuresiGun} gün",
                IsinBitisTarihi = sozlesme.SozlesmeBitisTarihi.ToString("dd/MM/yyyy", culture),
                SozlesmeBedeli = $"{sozlesme.SozlesmeBedeli.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)}",
                HakedisOdemeDovizKuru = sozlesme.HakedisOdemeDovizKuru.ToString("N4", culture),
                AvansTutari = $"{sozlesme.AvansTutariYuzde.ToString("N2", culture)}% ({sozlesme.AvansTutari.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)})",
                AvansKesintisi = $"{sozlesme.AvansKesintisiYuzde.ToString("N2", culture)}% ({sozlesme.AvansKesintisi.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)})",
                IhzaratMiktari = $"{sozlesme.IhzaratMiktariYuzde.ToString("N2", culture)}% ({sozlesme.IhzaratMiktari.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)})",
                AvansTeminatMektubu = $"{sozlesme.AvansTeminatMektubuMiktari.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)} - {sozlesme.AvansTeminatMektubuSuresiGun} gün",
                KesinTeminatMektubu = $"{sozlesme.KesinTeminatMektubuMiktari.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)} - {sozlesme.KesinTeminatMektubuSuresiGun} gün",
                NakitTeminat = $"{sozlesme.NakitTeminatYuzde.ToString("N2", culture)}% ({sozlesme.NakitTeminatMiktari.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)})",
                KesinKabulSuresi = $"{sozlesme.KesinKabulSuresiGun} gün",

                // UPDATED: Show percentage and calculated amounts
                DamgaVergisi = $"{sozlesme.DamgaVergisiYuzde.ToString("N2", culture)}% ({sozlesme.DamgaVergisiTutari.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)})",
                Stopaj = $"{sozlesme.StopajYuzde.ToString("N2", culture)}% ({sozlesme.StopajTutari.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)})",
                KdvTevkifati = $"{sozlesme.KDVTevkifatiYuzde.ToString("N2", culture)}% ({sozlesme.KDVTevkifatiTutari.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)})",

                // UPDATED: Add new fields
                OdemeSekli = GetEnumDisplayName(sozlesme.EnumOdemeSekli),
                ToplamKesintiler = $"{sozlesme.ToplamKesintiler.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)}",
                NetOdenecekTutar = $"{sozlesme.NetOdenecekTutar.ToString("N2", culture)} {GetEnumDisplayName(sozlesme.EnumDovizTuru)}"
            };
        }

        public async Task<byte[]> GenerateCompleteSozlesmeWordAsync(long sozlesmeId, CancellationToken cancellationToken)
        {
            try
            {
                var sozlesme = await GetByIdAsync(sozlesmeId, cancellationToken);
                if (sozlesme == null)
                    return null;

                return _completeWordGenerator.GenerateCompleteSozlesmeWord(sozlesme);
            }
            catch (Exception ex)
            {
                throw new Exception($"Tam sözleşme Word belgesi oluşturma hatası: {ex.Message}", ex);
            }
        }

        // ADDITIONAL METHODS IMPLEMENTATION
        public async Task<FinancialCalculationResultModel> CalculateFinancialAmountsAsync(FinancialCalculationModel model)
        {
            return new FinancialCalculationResultModel
            {
                AvansTutari = model.SozlesmeBedeli * model.AvansTutariYuzde / 100,
                AvansKesintisi = model.SozlesmeBedeli * model.AvansKesintisiYuzde / 100,
                IhzaratMiktari = model.SozlesmeBedeli * model.IhzaratMiktariYuzde / 100,
                NakitTeminatMiktari = model.SozlesmeBedeli * model.NakitTeminatYuzde / 100,
                DamgaVergisiTutari = model.SozlesmeBedeli * model.DamgaVergisiYuzde / 100,
                KDVTevkifatiTutari = model.SozlesmeBedeli * model.KDVTevkifatiYuzde / 100,
                StopajTutari = model.SozlesmeBedeli * model.StopajYuzde / 100,
                ToplamKesintiler = (model.SozlesmeBedeli * model.AvansKesintisiYuzde / 100) +
                    (model.SozlesmeBedeli * model.IhzaratMiktariYuzde / 100) +
                    (model.SozlesmeBedeli * model.DamgaVergisiYuzde / 100) +
                    (model.SozlesmeBedeli * model.StopajYuzde / 100) +
                    (model.SozlesmeBedeli * model.KDVTevkifatiYuzde / 100),
                NetOdenecekTutar = model.SozlesmeBedeli -
                    ((model.SozlesmeBedeli * model.AvansKesintisiYuzde / 100) +
                    (model.SozlesmeBedeli * model.IhzaratMiktariYuzde / 100) +
                    (model.SozlesmeBedeli * model.DamgaVergisiYuzde / 100) +
                    (model.SozlesmeBedeli * model.StopajYuzde / 100) +
                    (model.SozlesmeBedeli * model.KDVTevkifatiYuzde / 100))
            };
        }

        public async Task<ContractDateValidationResultModel> ValidateContractDatesAsync(ContractDateValidationModel model)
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

        public async Task<ContractSummaryModel> GetContractSummaryAsync(long? projeId = null, long? sirketId = null)
        {
            var query = _sozlesmeReadRepository.GetAll(false)
                .Include(s => s.Proje)
                .Include(s => s.Sirket)
                .Where(s => s.Durum == CommonStatus.Active);

            if (projeId.HasValue)
                query = query.Where(s => s.ProjeId == projeId.Value);

            if (sirketId.HasValue)
                query = query.Where(s => s.SirketId == sirketId.Value);

            var contracts = await query.ToListAsync();

            return new ContractSummaryModel
            {
                TotalContracts = contracts.Count,
                ActiveContracts = contracts.Count(s => s.IsAktif == true),
                SignedContracts = contracts.Count(s => s.EnumSozlesmeImzaDurumu == EnumSozlesmeImzaDurumu.Imzalandi),
                PendingSignature = contracts.Count(s => s.EnumSozlesmeImzaDurumu == EnumSozlesmeImzaDurumu.ImzaBekliyor),
                ExpiringContracts = contracts.Count(s => (s.SozlesmeBitisTarihi - DateTime.Now).Days <= 30 && (s.SozlesmeBitisTarihi - DateTime.Now).Days >= 0),
                TotalContractValue = contracts.Sum(s => s.SozlesmeBedeli),
                TotalNetPayable = contracts.Sum(s => s.NetOdenecekTutar),
                TotalDeductions = contracts.Sum(s => s.ToplamKesintiler),
                ContractsByProjects = contracts.GroupBy(s => new { s.ProjeId, ProjeAdi = s.Proje?.ProjeAdi ?? "" })
                    .Select(g => new ContractsByProjectModel
                    {
                        ProjeId = g.Key.ProjeId,
                        ProjeAdi = g.Key.ProjeAdi,
                        ContractCount = g.Count(),
                        TotalValue = g.Sum(s => s.SozlesmeBedeli)
                    }).ToList(),
                ContractsByContractors = contracts
                    .Where(s => s.SirketId.HasValue && s.Sirket != null) // FIXED: Filter out null SirketId
                    .GroupBy(s => new { SirketId = s.SirketId.Value, SirketAd = s.Sirket.Ad ?? "" }) // FIXED: Use .Value for non-nullable
                    .Select(g => new ContractsByContractorModel
                    {
                        SirketId = g.Key.SirketId, // Now guaranteed to be non-nullable
                        SirketAd = g.Key.SirketAd,
                        ContractCount = g.Count(),
                        TotalValue = g.Sum(s => s.SozlesmeBedeli)
                    }).ToList()
            };
        }

        public async Task<List<SozlesmeListVM>> GetExpiringSozlesmesAsync(int daysFromNow = 30)
        {
            var expiringDate = DateTime.Now.AddDays(daysFromNow);

            var contracts = await _sozlesmeReadRepository.GetAll(false)
                .Include(s => s.Proje)
                .ThenInclude(p => p.Musteri)
                .Include(s => s.Sirket)
                .Where(s => s.Durum == CommonStatus.Active &&
                           s.IsAktif == true &&
                           s.SirketId.HasValue && // FIXED: Ensure SirketId is not null
                           s.SozlesmeBitisTarihi <= expiringDate)
                .OrderBy(s => s.SozlesmeBitisTarihi)
                .ToListAsync();

            return contracts.Select(s => new SozlesmeListVM
            {
                Id = s.Id,
                ProjeId = s.ProjeId,
                ProjeAdi = s.Proje?.ProjeAdi ?? "",
                IsverenUnvan = s.Proje?.Musteri?.Unvan ?? "",
                SirketId = s.SirketId.Value,
                SirketAd = s.Sirket?.Ad ?? "",
                SozlesmeNumarasi = s.SozlesmeNumarasi,
                SozlesmeKonusu = s.SozlesmeKonusu,
                SozlesmeBedeli = s.SozlesmeBedeli,
                SozlesmeImzaTarihi = s.SozlesmeImzaTarihi,
                SozlesmeBaslangicTarihi = s.SozlesmeBaslangicTarihi,
                SozlesmeBitisTarihi = s.SozlesmeBitisTarihi,
                EnumSozlesmeTuru = s.EnumSozlesmeTuru,
                EnumSozlesmeTuruAd = GetEnumDisplayName(s.EnumSozlesmeTuru),
                EnumSozlesmeImzaDurumu = s.EnumSozlesmeImzaDurumu,
                EnumSozlesmeImzaDurumuAd = GetEnumDisplayName(s.EnumSozlesmeImzaDurumu),
                EnumOdemeSekli = s.EnumOdemeSekli,
                EnumOdemeSekliAd = GetEnumDisplayName(s.EnumOdemeSekli),
                EnumDovizTuru = s.EnumDovizTuru,
                EnumDovizTuruAd = GetEnumDisplayName(s.EnumDovizTuru),// FIXED: Handle nullable bool
                EklemeTarih = s.EklemeTarih,
                Durum = s.Durum,
                DamgaVergisiTutari = s.DamgaVergisiTutari,
                KDVTevkifatiTutari = s.KDVTevkifatiTutari,
                StopajTutari = s.StopajTutari,
                ToplamKesintiler = s.ToplamKesintiler,
                NetOdenecekTutar = s.NetOdenecekTutar
            }).ToList();
        }

        public async Task<BulkContractOperationResultModel> BulkGenerateWordDocumentsAsync(BulkContractOperationModel model)
        {
            var results = new List<BulkContractOperationItemResult>();

            foreach (var sozlesmeId in model.SozlesmeIds)
            {
                try
                {
                    var wordBytes = await GenerateCompleteSozlesmeWordAsync(sozlesmeId, CancellationToken.None);

                    if (wordBytes != null && wordBytes.Length > 0)
                    {
                        results.Add(new BulkContractOperationItemResult
                        {
                            SozlesmeId = sozlesmeId,
                            IsSuccess = true,
                            FileName = $"tam_sozlesme_{sozlesmeId}_{DateTime.Now:yyyyMMdd_HHmmss}.docx",
                            FileData = Convert.ToBase64String(wordBytes)
                        });
                    }
                    else
                    {
                        results.Add(new BulkContractOperationItemResult
                        {
                            SozlesmeId = sozlesmeId,
                            IsSuccess = false,
                            ErrorMessage = "Sözleşme bulunamadı."
                        });
                    }
                }
                catch (Exception ex)
                {
                    results.Add(new BulkContractOperationItemResult
                    {
                        SozlesmeId = sozlesmeId,
                        IsSuccess = false,
                        ErrorMessage = ex.Message
                    });
                }
            }

            return new BulkContractOperationResultModel
            {
                Message = "Toplu Word belgesi oluşturma işlemi tamamlandı.",
                Results = results,
                SuccessCount = results.Count(r => r.IsSuccess),
                FailCount = results.Count(r => !r.IsSuccess)
            };
        }

        public async Task<BulkContractOperationResultModel> BulkGeneratePdfDocumentsAsync(BulkContractOperationModel model)
        {
            var results = new List<BulkContractOperationItemResult>();

            foreach (var sozlesmeId in model.SozlesmeIds)
            {
                try
                {
                    var pdfBytes = await GenerateCompactSozlesmePdfAsync(sozlesmeId, CancellationToken.None);

                    if (pdfBytes != null && pdfBytes.Length > 0)
                    {
                        results.Add(new BulkContractOperationItemResult
                        {
                            SozlesmeId = sozlesmeId,
                            IsSuccess = true,
                            FileName = $"sozlesme_raporu_{sozlesmeId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                            FileData = Convert.ToBase64String(pdfBytes)
                        });
                    }
                    else
                    {
                        results.Add(new BulkContractOperationItemResult
                        {
                            SozlesmeId = sozlesmeId,
                            IsSuccess = false,
                            ErrorMessage = "Sözleşme bulunamadı."
                        });
                    }
                }
                catch (Exception ex)
                {
                    results.Add(new BulkContractOperationItemResult
                    {
                        SozlesmeId = sozlesmeId,
                        IsSuccess = false,
                        ErrorMessage = ex.Message
                    });
                }
            }

            return new BulkContractOperationResultModel
            {
                Message = "Toplu PDF belgesi oluşturma işlemi tamamlandı.",
                Results = results,
                SuccessCount = results.Count(r => r.IsSuccess),
                FailCount = results.Count(r => !r.IsSuccess)
            };
        }

        // UPDATED: Generate HTML report with Sirket integration
        private string GenerateHtmlReport(Sozlesme sozlesme, CultureInfo culture)
        {
            var contractorDetails = GetContractorDetails(sozlesme);

            return $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <title>Sözleşme Bilgileri - {sozlesme.SozlesmeNumarasi}</title>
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
                            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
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
                            background: linear-gradient(135deg, #667eea, #764ba2);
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
                            color: #2b6cb0;
                            background: linear-gradient(135deg, #ebf4ff, #dbeafe);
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
                            <h1>SÖZLEŞME BİLGİLERİ</h1>
                            <div class='subtitle'>Detaylı Sözleşme Raporu - {sozlesme.SozlesmeNumarasi}</div>
                        </div>
                        
                        <div class='content-wrapper'>
                            <div class='info-section'>
                                <div class='section-title'>Temel Bilgiler</div>
                                
                                <div class='info-row'>
                                    <div class='label'>SÖZLEŞME NO</div>
                                    <div class='value highlight'>{sozlesme.SozlesmeNumarasi}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>İŞVEREN</div>
                                    <div class='value'>{sozlesme.Proje?.Musteri?.Unvan ?? ""}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>YÜKLENİCİ</div>
                                    <div class='value'>{sozlesme.YukleniciUnvan}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>YÜKLENİCİ BİLGİLERİ</div>
                                    <div class='value'>{contractorDetails}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>SÖZLEŞMENİN KONUSU</div>
                                    <div class='value'>{sozlesme.SozlesmeKonusu}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>SÖZLEŞMENİN CİNSİ</div>
                                    <div class='value'>{GetEnumDisplayName(sozlesme.EnumSozlesmeTuru)}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>ÖDEME ŞEKLİ</div>
                                    <div class='value'>{GetEnumDisplayName(sozlesme.EnumOdemeSekli)}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>İŞVEREN TEMSİLCİSİ VE İRTİBAT TELEFONU</div>
                                    <div class='value'>{sozlesme.IsverenTemsilcisi} - {sozlesme.IsverenTemsilcisiTelefon}</div>
                                </div>
                            </div>
                            
                            <div class='separator'></div>
                            
                            <div class='info-section'>
                                <div class='section-title'>Tarih Bilgileri</div>
                                
                                <div class='info-row'>
                                    <div class='label'>SÖZLEŞME İMZA TARİHİ</div>
                                    <div class='value date'>{sozlesme.SozlesmeImzaTarihi.ToString("dd.MM.yyyy", culture)}</div>
                                </div>
                                
                                {(sozlesme.YerTeslimTarihi.HasValue ? $@"
                                <div class='info-row'>
                                    <div class='label'>YER TESLİM TARİHİ</div>
                                    <div class='value date'>{sozlesme.YerTeslimTarihi.Value.ToString("dd.MM.yyyy", culture)}</div>
                                </div>" : "")}
                                
                                <div class='info-row'>
                                    <div class='label'>İŞİN SÜRESİ</div>
                                    <div class='value'>{sozlesme.IsinSuresiGun} gün</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>İŞİN BİTİŞ TARİHİ</div>
                                    <div class='value date'>{sozlesme.SozlesmeBitisTarihi.ToString("dd.MM.yyyy", culture)}</div>
                                </div>
                            </div>
                            
                            <div class='separator'></div>
                            
                            <div class='info-section'>
                                <div class='section-title'>Finansal Bilgiler</div>
                                
                                <div class='info-row'>
                                    <div class='label'>SÖZLEŞME BEDELİ</div>
                                    <div class='value currency highlight'>{sozlesme.SozlesmeBedeli.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>HAKEDİŞ ÖDEMELERİNE ESAS ALINACAK DÖVİZ KURU</div>
                                    <div class='value currency'>{sozlesme.HakedisOdemeDovizKuru.ToString("N4", culture)}</div>
                                </div>
                            </div>
                            
                            <div class='separator'></div>
                            
                            <div class='info-section'>
                                <div class='section-title'>Avans ve Kesinti Bilgileri</div>
                                
                                <div class='info-row'>
                                    <div class='label'>AVANS TUTARI</div>
                                    <div class='value percentage'>{sozlesme.AvansTutariYuzde.ToString("N2", culture)}% ({sozlesme.AvansTutari.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>AVANS KESİNTİSİ</div>
                                    <div class='value percentage'>{sozlesme.AvansKesintisiYuzde.ToString("N2", culture)}% ({sozlesme.AvansKesintisi.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>İHZARAT MİKTARI</div>
                                    <div class='value percentage'>{sozlesme.IhzaratMiktariYuzde.ToString("N2", culture)}% ({sozlesme.IhzaratMiktari.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})</div>
                                </div>
                            </div>
                            
                            <div class='separator'></div>
                            
                            <div class='info-section'>
                                <div class='section-title'>Teminat Bilgileri</div>
                                
                                <div class='info-row'>
                                    <div class='label'>AVANS TEMİNAT MEKTUBU MİKTARI VE SÜRESİ</div>
                                    <div class='value currency highlight'>{sozlesme.AvansTeminatMektubuMiktari.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)} - {sozlesme.AvansTeminatMektubuSuresiGun} gün</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>KESİN TEMİNAT MEKTUBU MİKTARI VE SÜRESİ</div>
                                    <div class='value currency highlight'>{sozlesme.KesinTeminatMektubuMiktari.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)} - {sozlesme.KesinTeminatMektubuSuresiGun} gün</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>NAKİT TEMİNAT</div>
                                    <div class='value percentage'>{sozlesme.NakitTeminatYuzde.ToString("N2", culture)}% ({sozlesme.NakitTeminatMiktari.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>KESİN KABUL SÜRESİ</div>
                                    <div class='value'>{sozlesme.KesinKabulSuresiGun} gün</div>
                                </div>
                            </div>
                            
                            <div class='separator'></div>
                            
                            <div class='info-section'>
                                <div class='section-title'>Vergi ve Kesinti Bilgileri</div>
                                
                                <div class='info-row'>
                                    <div class='label'>DAMGA VERGİSİ</div>
                                    <div class='value currency'>{sozlesme.DamgaVergisiYuzde.ToString("N2", culture)}% ({sozlesme.DamgaVergisiTutari.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>STOPAJ</div>
                                    <div class='value currency'>{sozlesme.StopajYuzde.ToString("N2", culture)}% ({sozlesme.StopajTutari.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>KDV TEVKİFATI</div>
                                    <div class='value currency'>{sozlesme.KDVTevkifatiYuzde.ToString("N2", culture)}% ({sozlesme.KDVTevkifatiTutari.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>TOPLAM KESİNTİLER</div>
                                    <div class='value currency highlight'>{sozlesme.ToplamKesintiler.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)}</div>
                                </div>
                                
                                <div class='info-row'>
                                    <div class='label'>NET ÖDENECEK TUTAR</div>
                                    <div class='value currency highlight'>{sozlesme.NetOdenecekTutar.ToString("N2", culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)}</div>
                                </div>
                            </div>
                            
                            {(string.IsNullOrWhiteSpace(sozlesme.Notlar) ? "" : $@"
                            <div class='separator'></div>
                            <div class='info-section'>
                                <div class='section-title'>Notlar</div>
                                <div class='info-row'>
                                    <div class='label'>NOTLAR</div>
                                    <div class='value'>{sozlesme.Notlar}</div>
                                </div>
                            </div>")}
                        </div>
                        
                        <div class='footer'>
                            <div class='footer-item'>
                                📅 Rapor Tarihi: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", culture)}
                            </div>
                            <div class='footer-item'>
                                🏗️ Proje: {sozlesme.Proje?.ProjeAdi ?? ""}
                            </div>
                        </div>
                    </div>
                </body>
                </html>
            ";
        }

        // UPDATED: Helper method for contractor details
        private string GetContractorDetails(Sozlesme sozlesme)
        {
            if (sozlesme.Sirket == null)
                return "";

            var details = new List<string>();

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciAdres))
                details.Add($"Adres: {sozlesme.YukleniciAdres}");

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciTelefon))
                details.Add($"Telefon: {sozlesme.YukleniciTelefon}");

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciEmail))
                details.Add($"E-posta: {sozlesme.YukleniciEmail}");

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciVergiNo))
                details.Add($"Vergi No: {sozlesme.YukleniciVergiNo}");

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciVergiDaire))
                details.Add($"Vergi Dairesi: {sozlesme.YukleniciVergiDaire}");

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciMersisNo))
                details.Add($"MERSİS No: {sozlesme.YukleniciMersisNo}");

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