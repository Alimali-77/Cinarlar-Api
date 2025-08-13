// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Abstractions\Services\IPozMetrajService.cs
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IPozMetrajService
    {
        Task<List<PozMetraj>> GetPozMetrajsAsync(PozMetrajFilterModel filterModel, CancellationToken cancellationToken);
        Task<PozMetraj> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreatePozMetrajAsync(PozMetraj model, CancellationToken cancellationToken);
        Task<(bool result, string errorMessage)> UpdatePozMetrajAsync(PozMetraj model, CancellationToken cancellationToken);
        Task<bool> DeletePozMetrajAsync(long id, CancellationToken cancellationToken);

        Task<List<PozMetrajSatinalmaVM>> SendToSatinalmaAsync(List<long> pozMetrajIds, CancellationToken cancellationToken);
        Task<bool> UpdatePozMetrajPricesFromSatinalmaAsync(long talepId, CancellationToken cancellationToken);

        // IsGrubu integration methods
        Task<List<PozMetraj>> GetPozMetrajsByIsGrubuAsync(long? yaklasikMaliyetId, long? altYukleniciSozlesmeId, long isGrubuId, bool includeChildren, CancellationToken cancellationToken);
        Task<bool> BulkUpdatePozMetrajIsGrubuAsync(List<long> pozMetrajIds, long? isGrubuId, CancellationToken cancellationToken);
        Task<List<IsGrubuMaliyetOzetVM>> GetIsGrubuMaliyetOzetAsync(long? yaklasikMaliyetId, long? altYukleniciSozlesmeId, CancellationToken cancellationToken);
        Task<List<IsGrubuPursantajVM>> GetIsGrubuPursantajAsync(long? yaklasikMaliyetId, long? altYukleniciSozlesmeId, CancellationToken cancellationToken);

        // Method to copy YaklasikMaliyet to HamMaliyet
        Task<CopyYaklasikMaliyetToHamMaliyetResponse> CopyYaklasikMaliyetToHamMaliyetAsync(List<long> pozMetrajIds, CancellationToken cancellationToken);

        // Excel import/export methods
        Task<PozMetrajExcelImportResponse> ImportPozMetrajFromExcelAsync(PozMetrajExcelImportRequest request, CancellationToken cancellationToken);
        Task<ExcelTemplateResponse> GeneratePozMetrajTemplateAsync();

        // Cost calculation method
        Task<TeknikOfisCostSummaryVM> GetTeknikOfisCostSummaryAsync(long? yaklasikMaliyetId, long? altYukleniciSozlesmeId, CancellationToken cancellationToken);

        // Notification methods for total recalculation
        Task NotifyYaklasikMaliyetTotalChangeAsync(long yaklasikMaliyetId, CancellationToken cancellationToken);
        Task NotifyAltYukleniciSozlesmeTotalChangeAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken);

        // NEW: Methods for AltYukleniciSozlesme specific operations
        Task<List<PozMetraj>> GetPozMetrajsByAltYukleniciSozlesmeAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken);
        Task<TeknikOfisCostSummaryVM> GetAltYukleniciSozlesmeCostSummaryAsync(long altYukleniciSozlesmeId, CancellationToken cancellationToken);
    }
}