// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Services\ExcelImportService.cs (FIXED)
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs; 
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.IsGrubus;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Pozs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using System.Text;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class ExcelImportService : IExcelImportService
    {
        private readonly IPozMetrajService _pozMetrajService; 
        private readonly IIsGrubuReadRepository _isGrubuReadRepository;
        private readonly IPozReadRepository _pozReadRepository;
        private readonly ILogger<ExcelImportService> _logger;

        private readonly Dictionary<string, EnumBirim> _birimMapping = new()
        {
            { "adet", EnumBirim.adet },
            { "metre", EnumBirim.metre },
            { "metrekare", EnumBirim.m2 },
            { "metreküp", EnumBirim.m3 },
            { "m2", EnumBirim.m2 },
            { "m3", EnumBirim.m3 },
            { "ton", EnumBirim.ton },
            { "kilogram", EnumBirim.kg },
            { "kg", EnumBirim.kg },
            { "litre", EnumBirim.lt },
            { "lt", EnumBirim.lt },
            { "santimetre", EnumBirim.cm },
            { "cm", EnumBirim.cm },
            { "milimetre", EnumBirim.mm },
            { "mm", EnumBirim.mm },
            { "hizmet", EnumBirim.hizmet },
            { "varil", EnumBirim.varil },
            { "tüp", EnumBirim.tup },
            { "koli", EnumBirim.koli },
            { "paket", EnumBirim.paket },
            { "set", EnumBirim.set },
            { "torba", EnumBirim.torba },
            { "kova", EnumBirim.kova },
            { "rulo", EnumBirim.rulo },
            { "takım", EnumBirim.takim },
            { "kutu", EnumBirim.kutu }
        };

        public ExcelImportService(
            IPozMetrajService pozMetrajService, 
            IIsGrubuReadRepository isGrubuReadRepository,
            IPozReadRepository pozReadRepository,
            ILogger<ExcelImportService> logger)
        {
            _pozMetrajService = pozMetrajService; 
            _isGrubuReadRepository = isGrubuReadRepository;
            _pozReadRepository = pozReadRepository;
            _logger = logger;
        }

        public async Task<PozMetrajExcelImportResponse> ImportPozMetrajFromExcelAsync(
            long yaklasikMaliyetId,
            long isGrubuId,
            IFormFile excelFile,
            CancellationToken cancellationToken)
        {
            var response = new PozMetrajExcelImportResponse();
            try
            {
                _logger.LogInformation("Starting Excel import for YaklasikMaliyet: {YaklasikMaliyetId}, IsGrubu: {IsGrubuId}",
                    yaklasikMaliyetId, isGrubuId);

                // Validate file
                if (!ValidateExcelFile(excelFile, out var validationErrors))
                {
                    response.IsSuccess = false;
                    response.GeneralErrors = validationErrors;
                    response.ErrorMessage = "Excel dosyası geçersiz";
                    return response;
                }

                // Validate IsGrubu exists
                var isGrubu = await _isGrubuReadRepository
                    .GetWhere(ig => ig.Id == isGrubuId && ig.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (isGrubu == null)
                {
                    response.IsSuccess = false;
                    response.ErrorMessage = "Seçilen iş grubu bulunamadı veya aktif değil";
                    return response;
                }

                // Parse Excel data
                var excelData = await ParseExcelFileAsync(excelFile);
                response.TotalRows = excelData.Count;

                if (excelData.Count == 0)
                {
                    response.IsSuccess = false;
                    response.ErrorMessage = "Excel dosyasında veri bulunamadı";
                    return response;
                }

                // Process each row
                foreach (var rowData in excelData)
                {
                    var result = await ProcessRowDataAsync(yaklasikMaliyetId, isGrubuId, rowData, cancellationToken);
                    response.Results.Add(result);

                    if (result.IsSuccess)
                        response.SuccessCount++;
                    else
                        response.ErrorCount++;
                }

                response.IsSuccess = response.SuccessCount > 0;

                _logger.LogInformation("Excel import completed. Success: {SuccessCount}, Errors: {ErrorCount}",
                    response.SuccessCount, response.ErrorCount);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during Excel import");
                response.IsSuccess = false;
                response.ErrorMessage = $"Excel import hatası: {ex.Message}";
                return response;
            }
        }

        public async Task<List<PozMetrajExcelRowData>> ParseExcelFileAsync(IFormFile excelFile)
        {
            var rowDataList = new List<PozMetrajExcelRowData>();
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using var stream = new MemoryStream();
                await excelFile.CopyToAsync(stream);
                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null)
                {
                    _logger.LogWarning("Excel dosyasında çalışma sayfası bulunamadı");
                    return rowDataList;
                }

                var rowCount = worksheet.Dimension?.Rows ?? 0;

                // Skip header row, start from row 2
                for (int row = 2; row <= rowCount; row++)
                {
                    var rowData = new PozMetrajExcelRowData
                    {
                        RowNumber = row,
                        PozNo = GetCellValue(worksheet, row, 1)?.Trim() ?? "",
                        ImalatinCinsi = GetCellValue(worksheet, row, 2)?.Trim() ?? "",
                        Birim = GetCellValue(worksheet, row, 3)?.Trim() ?? "",
                        Miktar = ParseDecimal(GetCellValue(worksheet, row, 4)),
                        BirimFiyat = ParseDecimal(GetCellValue(worksheet, row, 5)),
                        Mahal = GetCellValue(worksheet, row, 6)?.Trim() ?? "",
                        IscilikNakliyeMontaj = ParseNullableDecimal(GetCellValue(worksheet, row, 7)),
                        Malzeme = ParseNullableDecimal(GetCellValue(worksheet, row, 8))
                    };

                    // Skip completely empty rows
                    if (string.IsNullOrWhiteSpace(rowData.PozNo) &&
                        string.IsNullOrWhiteSpace(rowData.ImalatinCinsi) &&
                        rowData.Miktar == 0 && rowData.BirimFiyat == 0)
                    {
                        continue;
                    }

                    rowDataList.Add(rowData);
                }

                _logger.LogInformation("Parsed {Count} rows from Excel file", rowDataList.Count);
                return rowDataList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing Excel file");
                throw new InvalidOperationException($"Excel dosyası okunurken hata: {ex.Message}");
            }
        }

        public bool ValidateExcelFile(IFormFile excelFile, out List<string> errors)
        {
            errors = new List<string>();

            if (excelFile == null)
            {
                errors.Add("Excel dosyası seçilmedi");
                return false;
            }

            if (excelFile.Length == 0)
            {
                errors.Add("Excel dosyası boş");
                return false;
            }

            if (excelFile.Length > 10 * 1024 * 1024) // 10MB limit
            {
                errors.Add("Excel dosyası çok büyük (maksimum 10MB)");
                return false;
            }

            var allowedExtensions = new[] { ".xlsx", ".xls" };
            var extension = Path.GetExtension(excelFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                errors.Add("Geçersiz dosya formatı. Sadece .xlsx ve .xls dosyaları desteklenir");
                return false;
            }

            return true;
        }

        public async Task<ExcelTemplateResponse> GeneratePozMetrajTemplateAsync()
        {
            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using var package = new ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("PozMetraj Template");

                // Headers
                var headers = new[]
                {
                    "PozNo", "ImalatinCinsi", "Birim", "Miktar", "BirimFiyat",
                    "Mahal", "IscilikNakliyeMontaj", "Malzeme"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                }

                // Sample data
                var sampleRows = new object[,]
                {
                    { "02.110.1001", "Temel kazısı", "Metreküp", 25.50, 250.00, "Zemin Kat", 180.00, 120.00 },
                    { "02.110.1002", "Kaba tesviye", "Metrekare", 85.75, 45.00, "Zemin Kat", 25.00, 15.00 },
                    { "02.110.1003", "İnce tesviye", "Metrekare", 85.75, 35.00, "Zemin Kat", 20.00, 10.00 },
                    { "MANUEL.001", "Özel kazı işi", "Metreküp", 5.00, 300.00, "Zemin Kat", 200.00, 150.00 }
                };

                for (int row = 0; row < sampleRows.GetLength(0); row++)
                {
                    for (int col = 0; col < sampleRows.GetLength(1); col++)
                    {
                        worksheet.Cells[row + 2, col + 1].Value = sampleRows[row, col];
                    }
                }

                // Auto-fit columns
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Add instructions
                var instructionSheet = package.Workbook.Worksheets.Add("Kullanım Kılavuzu");
                var instructions = new[]
                {
                    "PozMetraj Excel İçe Aktarma Kılavuzu",
                    "",
                    "Gerekli Alanlar:",
                    "- PozNo: Poz numarası (örn: 02.110.1001 veya MANUEL.001)",
                    "- ImalatinCinsi: İmalatın açıklaması",
                    "- Birim: Birim türü (Adet, Metre, Metrekare, Metreküp, vb.)",
                    "- Miktar: Sayısal değer",
                    "- BirimFiyat: Birim fiyat (₺)",
                    "",
                    "İsteğe Bağlı Alanlar:",
                    "- Mahal: Mahal tanımı",
                    "- IscilikNakliyeMontaj: İşçilik+Nakliye+Montaj maliyeti (₺)",
                    "- Malzeme: Malzeme maliyeti (₺)",
                    "",
                    "Desteklenen Birim Türleri:",
                    "Adet, Metre, Metrekare, Metreküp, Ton, Kilogram, Litre,",
                    "Santimetre, Milimetre, Hizmet, Varil, Tüp, Koli, Paket,",
                    "Set, Torba, Kova, Rulo, Takım, Kutu",
                    "",
                    "Notlar:",
                    "- İlk satır başlık satırıdır, değiştirmeyin",
                    "- Boş satırlar atlanır",
                    "- Poz numarası sistemde yoksa 'Elle Giriş' olarak işaretlenir"
                };

                for (int i = 0; i < instructions.Length; i++)
                {
                    instructionSheet.Cells[i + 1, 1].Value = instructions[i];
                    if (i == 0) instructionSheet.Cells[i + 1, 1].Style.Font.Bold = true;
                }

                instructionSheet.Cells[instructionSheet.Dimension.Address].AutoFitColumns();

                var fileContent = package.GetAsByteArray();

                return new ExcelTemplateResponse
                {
                    FileContent = fileContent,
                    FileName = "PozMetraj_Import_Template.xlsx",
                    ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating Excel template");
                throw new InvalidOperationException($"Template oluşturulurken hata: {ex.Message}");
            }
        }

        private async Task<PozMetrajImportResult> ProcessRowDataAsync(
            long yaklasikMaliyetId,
            long isGrubuId,
            PozMetrajExcelRowData rowData,
            CancellationToken cancellationToken)
        {
            var result = new PozMetrajImportResult
            {
                RowNumber = rowData.RowNumber,
                PozNo = rowData.PozNo,
                ImalatinCinsi = rowData.ImalatinCinsi
            };

            try
            {
                // Validate required fields
                var validationErrors = ValidateRowData(rowData);
                if (validationErrors.Any())
                {
                    result.IsSuccess = false;
                    result.ValidationErrors = validationErrors;
                    result.ErrorMessage = string.Join(", ", validationErrors);
                    return result;
                }

                // Convert Birim to EnumBirim
                if (!TryParseBirim(rowData.Birim, out var enumBirim))
                {
                    result.IsSuccess = false;
                    result.ErrorMessage = $"Geçersiz birim: {rowData.Birim}";
                    return result;
                }

                // Check if Poz exists in database
                var existingPoz = await _pozReadRepository
                    .GetWhere(p => p.PozNo.ToLower() == rowData.PozNo.ToLower() && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                // Create PozMetraj
                var pozMetraj = new PozMetraj
                {
                    YaklasikMaliyetId = yaklasikMaliyetId,
                    IsGrubuId = isGrubuId,
                    PozId = existingPoz?.Id,
                    PozNo = rowData.PozNo,
                    ImalatinCinsi = rowData.ImalatinCinsi,
                    EnumBirim = enumBirim,
                    Miktar = rowData.Miktar,
                    BirimFiyat = rowData.BirimFiyat,
                    Mahal = rowData.Mahal,
                    IsElleGiris = existingPoz == null, // True if Poz doesn't exist in database
                    IscilikNakliyeMontaj = rowData.IscilikNakliyeMontaj,
                    Malzeme = rowData.Malzeme
                };

                // Use the correct service and explicit variable types
                var (isSuccess, pozMetrajId) = await _pozMetrajService.CreatePozMetrajAsync(pozMetraj, cancellationToken);

                if (isSuccess)
                {
                    result.IsSuccess = true;
                    result.PozMetrajId = pozMetrajId;
                    _logger.LogDebug("Successfully created PozMetraj for row {RowNumber}: {PozNo}",
                        rowData.RowNumber, rowData.PozNo);
                }
                else
                {
                    result.IsSuccess = false;
                    result.ErrorMessage = "PozMetraj oluşturulamadı";
                    _logger.LogWarning("Failed to create PozMetraj for row {RowNumber}: {PozNo}",
                        rowData.RowNumber, rowData.PozNo);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing row {RowNumber}: {PozNo}", rowData.RowNumber, rowData.PozNo);
                result.IsSuccess = false;
                result.ErrorMessage = $"Satır işlenirken hata: {ex.Message}";
                return result;
            }
        }

        private List<string> ValidateRowData(PozMetrajExcelRowData rowData)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(rowData.PozNo))
                errors.Add("PozNo boş olamaz");

            if (string.IsNullOrWhiteSpace(rowData.ImalatinCinsi))
                errors.Add("ImalatinCinsi boş olamaz");

            if (string.IsNullOrWhiteSpace(rowData.Birim))
                errors.Add("Birim boş olamaz");

            if (rowData.Miktar <= 0)
                errors.Add("Miktar 0'dan büyük olmalı");

            if (rowData.BirimFiyat <= 0)
                errors.Add("BirimFiyat 0'dan büyük olmalı");

            return errors;
        }

        private bool TryParseBirim(string birimText, out EnumBirim enumBirim)
        {
            enumBirim = EnumBirim.adet;

            if (string.IsNullOrWhiteSpace(birimText))
                return false;

            var normalizedBirim = birimText.ToLowerInvariant()
                .Replace("ü", "u")
                .Replace("ğ", "g")
                .Replace("ş", "s")
                .Replace("ç", "c")
                .Replace("ı", "i")
                .Replace("ö", "o")
                .Trim();

            return _birimMapping.TryGetValue(normalizedBirim, out enumBirim) ||
                   _birimMapping.TryGetValue(birimText.ToLowerInvariant().Trim(), out enumBirim);
        }

        private string GetCellValue(ExcelWorksheet worksheet, int row, int col)
        {
            try
            {
                var cell = worksheet.Cells[row, col];
                return cell.Value?.ToString() ?? "";
            }
            catch
            {
                return "";
            }
        }

        private decimal ParseDecimal(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;

            // Handle different decimal separators
            value = value.Replace(",", ".");

            if (decimal.TryParse(value, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var result))
                return result;

            return 0;
        }

        private decimal? ParseNullableDecimal(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var parsed = ParseDecimal(value);
            return parsed == 0 ? null : parsed;
        }
    }
}