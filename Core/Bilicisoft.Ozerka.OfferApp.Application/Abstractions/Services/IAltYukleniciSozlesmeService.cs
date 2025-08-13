// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Abstractions\Services\IAltYukleniciSozlesmeService.cs

using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IAltYukleniciSozlesmeService
    {
        Task<(int totalCount, List<AltYukleniciSozlesme> datas)> GetFilterAsync(int page, int size, long? sozlesmeId, string query, long? tedarikciId, bool? isAktif, CancellationToken cancellationToken);
        Task<AltYukleniciSozlesme> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(AltYukleniciSozlesme model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(AltYukleniciSozlesme model, CancellationToken cancellationToken);

        // PDF and Document Generation
        Task<byte[]> GenerateAltYukleniciSozlesmeKapakAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken);
        Task<byte[]> GenerateCompactAltYukleniciSozlesmePdfAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken);
        Task<byte[]> GenerateModernAltYukleniciSozlesmePdfAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken);
        Task<byte[]> GenerateCompleteAltYukleniciSozlesmeWordAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken);
        Task<AltYukleniciSozlesmeBilgileriRaporuVM> GetAltYukleniciSozlesmeBilgileriRaporuAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken);

        // Validation Methods
        Task<bool> ValidateAltYukleniciContractDatesAsync(DateTime sozlesmeImzaTarihi, DateTime? yerTeslimTarihi, DateTime sozlesmeBaslangicTarihi, DateTime sozlesmeBitisTarihi, int isinSuresiGun);
        Task<bool> ValidateAltYukleniciFinancialDataAsync(decimal sozlesmeBedeli, decimal avansTutariYuzde, decimal avansKesintisiYuzde, decimal kesinTeminatTutari);
        Task<bool> CheckAltYukleniciSozlesmeNumarasiUniqueAsync(string sozlesmeNumarasi, long? excludeId, CancellationToken cancellationToken);

        // Financial Calculations
        Task<AltYukleniciFinancialCalculationResultModel> CalculateAltYukleniciFinancialAmountsAsync(AltYukleniciFinancialCalculationModel model);
        Task<ContractDateValidationResultModel> ValidateAltYukleniciContractDatesAsync(ContractDateValidationModel model);
        Task<AltYukleniciContractSummaryModel> GetAltYukleniciContractSummaryAsync(long? sozlesmeId = null, long? tedarikciId = null);
        Task<List<AltYukleniciSozlesmeListVM>> GetExpiringAltYukleniciSozlesmesAsync(int daysFromNow = 30);

        // Bulk Operations
        Task<BulkContractOperationResultModel> BulkGenerateAltYukleniciWordDocumentsAsync(BulkContractOperationModel model);
        Task<BulkContractOperationResultModel> BulkGenerateAltYukleniciPdfDocumentsAsync(BulkContractOperationModel model);

        // Poz Assignment Methods
        Task<bool> AssignPozToAltYukleniciAsync(long altYukleniciSozlesmeId, List<long> pozMetrajIds, CancellationToken cancellationToken);
        Task<bool> AssignPartialPozToAltYukleniciAsync(long altYukleniciSozlesmeId, List<PartialPozAssignmentModel> assignments, CancellationToken cancellationToken);
        Task<bool> RemovePozFromAltYukleniciAsync(long altYukleniciPozAtamaId, CancellationToken cancellationToken);
        Task<bool> UpdateAssignedPozAsync(long pozAtamaId, decimal miktar, decimal birimFiyat, string notlar, CancellationToken cancellationToken);
        Task<List<AltYukleniciPozAtama>> GetAltYukleniciPozAtamasAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken);
        Task<List<PozMetrajWithoutAltYukleniciVM>> GetPozMetrajWithoutAltYukleniciAsync(long projeId, CancellationToken cancellationToken);
        Task<decimal> GetAvailableQuantityAsync(long pozMetrajId, CancellationToken cancellationToken);
        Task<AltYukleniciSozlesmeDetailVM> GetAltYukleniciSozlesmeDetailAsync(long id, CancellationToken cancellationToken);
        Task<List<AltYukleniciPozAtama>> GetAltYukleniciPozAtamasByFilterAsync(AltYukleniciPozAtamaFilterModel filterModel, CancellationToken cancellationToken);
        Task<List<AltYukleniciIsGrubuSummaryVM>> GetAltYukleniciIsGrubuSummaryAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken);
        Task<bool> BulkUpdateAltYukleniciPozAtamaIsGrubuAsync(List<long> pozAtamaIds, long? isGrubuId, CancellationToken cancellationToken);
    }
}