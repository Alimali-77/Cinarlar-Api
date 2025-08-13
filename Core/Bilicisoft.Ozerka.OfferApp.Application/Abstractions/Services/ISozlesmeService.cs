// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Abstractions\Services\ISozlesmeService.cs

using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ISozlesmeService
    {
        Task<(int totalCount, List<Sozlesme> datas)> GetFilterAsync(int page, int size, long? projeId, string query, long? sirketId, long? taserconId, CancellationToken cancellationToken);
        Task<Sozlesme> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Sozlesme model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Sozlesme model, CancellationToken cancellationToken);
        Task<List<SozlesmeDokuman>> GetSozlesmeDokumansAsync(long sozlesmeId, CancellationToken cancellationToken);
        Task<(bool result, long id)> UploadSozlesmeDokumanAsync(long sozlesmeId, IFormFile file, EnumSozlesmeDokumanTuru dokumanTuru, CancellationToken cancellationToken);
        Task<bool> DeleteSozlesmeDokumanAsync(long id, CancellationToken cancellationToken);
        Task<byte[]> GenerateSozlesmeKapakAsync(long sozlesmeId, CancellationToken cancellationToken);
        Task<byte[]> GenerateModernSozlesmePdfAsync(long sozlesmeId, CancellationToken cancellationToken);
        Task<byte[]> GenerateCompactSozlesmePdfAsync(long sozlesmeId, CancellationToken cancellationToken);
        Task<SozlesmeBilgileriRaporuVM> GetSozlesmeBilgileriRaporuAsync(long sozlesmeId, CancellationToken cancellationToken);
        Task<bool> ValidateContractDatesAsync(DateTime sozlesmeImzaTarihi, DateTime? yerTeslimTarihi, DateTime sozlesmeBaslangicTarihi, DateTime sozlesmeBitisTarihi, int isinSuresiGun);

        // UPDATED: Fixed signature with percentage-based parameters
        Task<bool> ValidateFinancialDataAsync(decimal sozlesmeBedeli, decimal avansTutariYuzde, decimal avansKesintisiYuzde, decimal ihzaratMiktariYuzde, decimal nakitTeminatYuzde, decimal damgaVergisiYuzde, decimal kdvTevkifatiYuzde, decimal stopajYuzde);

        Task<bool> CheckSozlesmeNumarasiUniqueAsync(string sozlesmeNumarasi, long? excludeId, CancellationToken cancellationToken);
        Task<byte[]> GenerateCompleteSozlesmeWordAsync(long sozlesmeId, CancellationToken cancellationToken);

        // ADDITIONAL METHODS
        Task<FinancialCalculationResultModel> CalculateFinancialAmountsAsync(FinancialCalculationModel model);
        Task<ContractDateValidationResultModel> ValidateContractDatesAsync(ContractDateValidationModel model);
        Task<ContractSummaryModel> GetContractSummaryAsync(long? projeId = null, long? sirketId = null);
        Task<List<SozlesmeListVM>> GetExpiringSozlesmesAsync(int daysFromNow = 30);
        Task<BulkContractOperationResultModel> BulkGenerateWordDocumentsAsync(BulkContractOperationModel model);
        Task<BulkContractOperationResultModel> BulkGeneratePdfDocumentsAsync(BulkContractOperationModel model);
    }
}