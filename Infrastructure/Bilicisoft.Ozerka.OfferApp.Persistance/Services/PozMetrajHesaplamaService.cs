// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Services\PozMetrajHesaplamaService.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajHesaplamas;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajHesaplamas;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class PozMetrajHesaplamaService : IPozMetrajHesaplamaService
    {
        private readonly IPozMetrajHesaplamaReadRepository _hesaplamaReadRepository;
        private readonly IPozMetrajHesaplamaWriteRepository _hesaplamaWriteRepository;
        private readonly IPozMetrajReadRepository _pozMetrajReadRepository;
        private readonly IPozMetrajWriteRepository _pozMetrajWriteRepository;
        private readonly BilicisoftSPKDbContext _context;
        private readonly ILogger<PozMetrajHesaplamaService> _logger;

        public PozMetrajHesaplamaService(
            IPozMetrajHesaplamaReadRepository hesaplamaReadRepository,
            IPozMetrajHesaplamaWriteRepository hesaplamaWriteRepository,
            IPozMetrajReadRepository pozMetrajReadRepository,
            IPozMetrajWriteRepository pozMetrajWriteRepository,
            BilicisoftSPKDbContext context,
            ILogger<PozMetrajHesaplamaService> logger)
        {
            _hesaplamaReadRepository = hesaplamaReadRepository;
            _hesaplamaWriteRepository = hesaplamaWriteRepository;
            _pozMetrajReadRepository = pozMetrajReadRepository;
            _pozMetrajWriteRepository = pozMetrajWriteRepository;
            _context = context;
            _logger = logger;
        }

        public async Task<List<PozMetrajHesaplamaVM>> GetByPozMetrajIdAsync(long pozMetrajId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Getting calculations for PozMetraj ID: {PozMetrajId}", pozMetrajId);

                var hesaplamalar = await _hesaplamaReadRepository
                    .GetWhere(h => h.PozMetrajId == pozMetrajId && h.Durum == CommonStatus.Active)
                    .OrderBy(h => h.Sira)
                    .ToListAsync(cancellationToken);

                _logger.LogInformation("Found {Count} calculations for PozMetraj ID: {PozMetrajId}", hesaplamalar.Count, pozMetrajId);

                return hesaplamalar.Select(h => new PozMetrajHesaplamaVM
                {
                    Id = h.Id,
                    PozMetrajId = h.PozMetrajId,
                    Aciklama = h.Aciklama ?? "",
                    Adet = h.Adet,
                    Boy = h.Boy,
                    En = h.En,
                    Yukseklik = h.Yukseklik,
                    Azi = h.Azi,
                    IsMinha = h.IsMinha,
                    Sira = h.Sira,
                    EklemeTarih = h.EklemeTarih,
                    GuncellemeTarih = h.GuncellemeTarih
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting calculations for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                return new List<PozMetrajHesaplamaVM>();
            }
        }

        public async Task<PozMetrajHesaplamaVM> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var hesaplama = await _hesaplamaReadRepository
                    .GetWhere(h => h.Id == id && h.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (hesaplama == null)
                    return null;

                return new PozMetrajHesaplamaVM
                {
                    Id = hesaplama.Id,
                    PozMetrajId = hesaplama.PozMetrajId,
                    Aciklama = hesaplama.Aciklama ?? "",
                    Adet = hesaplama.Adet,
                    Boy = hesaplama.Boy,
                    En = hesaplama.En,
                    Yukseklik = hesaplama.Yukseklik,
                    Azi = hesaplama.Azi,
                    IsMinha = hesaplama.IsMinha,
                    Sira = hesaplama.Sira,
                    EklemeTarih = hesaplama.EklemeTarih,
                    GuncellemeTarih = hesaplama.GuncellemeTarih
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting calculation by ID: {Id}", id);
                return null;
            }
        }

        public async Task<(bool result, long id)> CreateAsync(PozMetrajHesaplamaCreateModel model, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Creating calculation for PozMetraj ID: {PozMetrajId}", model.PozMetrajId);

                // Validate PozMetraj exists and is active
                var pozMetraj = await _pozMetrajReadRepository
                    .GetWhere(p => p.Id == model.PozMetrajId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (pozMetraj == null)
                {
                    _logger.LogWarning("PozMetraj not found or inactive: {PozMetrajId}", model.PozMetrajId);
                    return (false, 0);
                }

                var hesaplama = new PozMetrajHesaplama
                {
                    PozMetrajId = model.PozMetrajId,
                    Aciklama = model.Aciklama?.Trim() ?? "",
                    Adet = model.Adet,
                    Boy = model.Boy,
                    En = model.En,
                    Yukseklik = model.Yukseklik,
                    Azi = model.Adet * model.Boy * model.En * model.Yukseklik,
                    IsMinha = CheckIsMinha(model.Aciklama),
                    Sira = model.Sira,
                    Durum = CommonStatus.Active,
                    EklemeTarih = DateTime.Now
                };

                var (result, entity) = await _hesaplamaWriteRepository.InsertAsync(hesaplama, cancellationToken);

                if (result)
                {
                    await _hesaplamaWriteRepository.SaveAsync();
                    await UpdatePozMetrajMiktarAsync(model.PozMetrajId, cancellationToken);

                    _logger.LogInformation("Successfully created calculation with ID: {Id}", entity.Id);
                    return (true, entity.Id);
                }

                _logger.LogWarning("Failed to insert calculation for PozMetraj ID: {PozMetrajId}", model.PozMetrajId);
                return (false, 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating calculation for PozMetraj ID: {PozMetrajId}", model.PozMetrajId);
                return (false, 0);
            }
        }

        public async Task<bool> UpdateAsync(PozMetrajHesaplamaUpdateModel model, CancellationToken cancellationToken)
        {
            try
            {
                var hesaplama = await _hesaplamaReadRepository
                    .GetWhere(h => h.Id == model.Id && h.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (hesaplama == null)
                    return false;

                hesaplama.Aciklama = model.Aciklama?.Trim() ?? "";
                hesaplama.Adet = model.Adet;
                hesaplama.Boy = model.Boy;
                hesaplama.En = model.En;
                hesaplama.Yukseklik = model.Yukseklik;
                hesaplama.Azi = model.Adet * model.Boy * model.En * model.Yukseklik;
                hesaplama.IsMinha = CheckIsMinha(model.Aciklama);
                hesaplama.Sira = model.Sira;
                hesaplama.GuncellemeTarih = DateTime.Now;

                bool result = await _hesaplamaWriteRepository.UpdateAsync(hesaplama);

                if (result)
                {
                    await _hesaplamaWriteRepository.SaveAsync();
                    await UpdatePozMetrajMiktarAsync(model.PozMetrajId, cancellationToken);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating calculation ID: {Id}", model.Id);
                return false;
            }
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var hesaplama = await _hesaplamaReadRepository
                    .GetWhere(h => h.Id == id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (hesaplama == null)
                    return false;

                long pozMetrajId = hesaplama.PozMetrajId;

                hesaplama.Durum = CommonStatus.Deactive;
                hesaplama.GuncellemeTarih = DateTime.Now;

                bool result = await _hesaplamaWriteRepository.UpdateAsync(hesaplama);

                if (result)
                {
                    await _hesaplamaWriteRepository.SaveAsync();
                    await UpdatePozMetrajMiktarAsync(pozMetrajId, cancellationToken);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting calculation ID: {Id}", id);
                return false;
            }
        }

        public async Task<bool> DeleteByPozMetrajIdAsync(long pozMetrajId, CancellationToken cancellationToken)
        {
            try
            {
                var hesaplamalar = await _hesaplamaReadRepository
                    .GetWhere(h => h.PozMetrajId == pozMetrajId && h.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                foreach (var hesaplama in hesaplamalar)
                {
                    hesaplama.Durum = CommonStatus.Deactive;
                    hesaplama.GuncellemeTarih = DateTime.Now;
                    await _hesaplamaWriteRepository.UpdateAsync(hesaplama);
                }

                await _hesaplamaWriteRepository.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting calculations for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                return false;
            }
        }

        //  Enhanced bulk save method that ensures miktar is properly calculated and saved
        public async Task<bool> BulkSaveAsync(long pozMetrajId, List<PozMetrajHesaplamaCreateModel> hesaplamalar, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Bulk saving {Count} calculations for PozMetraj ID: {PozMetrajId}", hesaplamalar.Count, pozMetrajId);

                // Enhanced validation
                if (pozMetrajId <= 0)
                {
                    _logger.LogError("Invalid PozMetraj ID: {PozMetrajId}", pozMetrajId);
                    return false;
                }

                if (hesaplamalar == null || hesaplamalar.Count == 0)
                {
                    _logger.LogWarning("No calculations provided for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                    return false;
                }

                // Validate PozMetraj exists and is active
                var pozMetraj = await _pozMetrajReadRepository
                    .GetWhere(p => p.Id == pozMetrajId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (pozMetraj == null)
                {
                    _logger.LogError("PozMetraj not found or inactive: {PozMetrajId}", pozMetrajId);
                    return false;
                }

                // Using database transaction with isolation level
                using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
                try
                {
                    // Step 1: Deactivate existing calculations
                    var existingHesaplamalar = await _hesaplamaReadRepository
                        .GetWhere(h => h.PozMetrajId == pozMetrajId && h.Durum == CommonStatus.Active)
                        .ToListAsync(cancellationToken);

                    _logger.LogInformation("Deactivating {Count} existing calculations", existingHesaplamalar.Count);

                    foreach (var existing in existingHesaplamalar)
                    {
                        existing.Durum = CommonStatus.Deactive;
                        existing.GuncellemeTarih = DateTime.Now;
                        await _hesaplamaWriteRepository.UpdateAsync(existing);
                    }

                    // Step 2: Create new calculations and calculate total
                    _logger.LogInformation("Creating {Count} new calculations", hesaplamalar.Count);

                    var validCalculations = 0;
                    decimal totalPositiveAzi = 0;
                    decimal totalNegativeAzi = 0;

                    foreach (var model in hesaplamalar)
                    {
                        // Validate each calculation
                        if (model.Adet <= 0 || model.Boy <= 0 || model.En <= 0 || model.Yukseklik <= 0)
                        {
                            _logger.LogWarning("Invalid calculation values: Adet={Adet}, Boy={Boy}, En={En}, Yukseklik={Yukseklik}",
                                model.Adet, model.Boy, model.En, model.Yukseklik);
                            continue; // Skip invalid calculations
                        }

                        var azi = model.Adet * model.Boy * model.En * model.Yukseklik;
                        var isMinha = CheckIsMinha(model.Aciklama);

                        var hesaplama = new PozMetrajHesaplama
                        {
                            PozMetrajId = pozMetrajId,
                            Aciklama = model.Aciklama?.Trim() ?? "",
                            Adet = model.Adet,
                            Boy = model.Boy,
                            En = model.En,
                            Yukseklik = model.Yukseklik,
                            Azi = azi,
                            IsMinha = isMinha,
                            Sira = model.Sira,
                            Durum = CommonStatus.Active,
                            EklemeTarih = DateTime.Now
                        };

                        await _hesaplamaWriteRepository.InsertAsync(hesaplama, cancellationToken);
                        validCalculations++;

                        // Calculate totals for miktar
                        if (isMinha)
                        {
                            totalNegativeAzi += azi;
                        }
                        else
                        {
                            totalPositiveAzi += azi;
                        }
                    }

                    if (validCalculations == 0)
                    {
                        _logger.LogWarning("No valid calculations to save for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                        await transaction.RollbackAsync(cancellationToken);
                        return false;
                    }

                    // Step 3: Save calculation changes
                    await _hesaplamaWriteRepository.SaveAsync();

                    // Step 4: Update PozMetraj miktar with calculated value
                    var finalMiktar = Math.Max(0, totalPositiveAzi - totalNegativeAzi);
                    pozMetraj.Miktar = finalMiktar;
                    pozMetraj.GuncellemeTarih = DateTime.Now;

                    await _pozMetrajWriteRepository.UpdateAsync(pozMetraj);
                    await _pozMetrajWriteRepository.SaveAsync();

                    _logger.LogInformation("Updated PozMetraj {PozMetrajId} miktar to {Miktar} (Positive: {Positive}, Negative: {Negative})",
                        pozMetrajId, finalMiktar, totalPositiveAzi, totalNegativeAzi);

                    // Step 5: Commit transaction
                    await transaction.CommitAsync(cancellationToken);

                    _logger.LogInformation("Successfully bulk saved {ValidCount}/{TotalCount} calculations for PozMetraj ID: {PozMetrajId}",
                        validCalculations, hesaplamalar.Count, pozMetrajId);

                    return true;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    _logger.LogError(ex, "Transaction failed during bulk save for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk save for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                return false;
            }
        }

        public async Task<bool> ReorderAsync(long pozMetrajId, List<long> orderedIds, CancellationToken cancellationToken)
        {
            try
            {
                var hesaplamalar = await _hesaplamaReadRepository
                    .GetWhere(h => h.PozMetrajId == pozMetrajId && h.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                for (int i = 0; i < orderedIds.Count; i++)
                {
                    var hesaplama = hesaplamalar.FirstOrDefault(h => h.Id == orderedIds[i]);
                    if (hesaplama != null)
                    {
                        hesaplama.Sira = i + 1;
                        hesaplama.GuncellemeTarih = DateTime.Now;
                        await _hesaplamaWriteRepository.UpdateAsync(hesaplama);
                    }
                }

                await _hesaplamaWriteRepository.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reordering calculations for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                return false;
            }
        }

        public async Task<decimal> CalculateTotalMiktarAsync(long pozMetrajId, CancellationToken cancellationToken)
        {
            try
            {
                var hesaplamalar = await _hesaplamaReadRepository
                    .GetWhere(h => h.PozMetrajId == pozMetrajId && h.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                decimal total = 0;

                foreach (var hesaplama in hesaplamalar)
                {
                    if (hesaplama.IsMinha)
                    {
                        total -= hesaplama.Azi; // Subtract if "minha"
                    }
                    else
                    {
                        total += hesaplama.Azi; // Add normally
                    }
                }

                var result = Math.Max(0, total); // Ensure non-negative result
                _logger.LogInformation("Calculated total miktar for PozMetraj {PozMetrajId}: {Total}", pozMetrajId, result);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating total miktar for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                return 0;
            }
        }

        public async Task<bool> UpdatePozMetrajMiktarAsync(long pozMetrajId, CancellationToken cancellationToken)
        {
            try
            {
                var pozMetraj = await _pozMetrajReadRepository
                    .GetWhere(p => p.Id == pozMetrajId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (pozMetraj == null)
                    return false;

                decimal calculatedMiktar = await CalculateTotalMiktarAsync(pozMetrajId, cancellationToken);

                // Only update if there are calculations, otherwise keep manual value
                var hasCalculations = await _hesaplamaReadRepository
                    .GetWhere(h => h.PozMetrajId == pozMetrajId && h.Durum == CommonStatus.Active)
                    .AnyAsync(cancellationToken);

                if (hasCalculations)
                {
                    pozMetraj.Miktar = calculatedMiktar;
                    pozMetraj.GuncellemeTarih = DateTime.Now;

                    bool result = await _pozMetrajWriteRepository.UpdateAsync(pozMetraj);
                    if (result)
                    {
                        await _pozMetrajWriteRepository.SaveAsync();
                        _logger.LogInformation("Updated PozMetraj {PozMetrajId} miktar to {Miktar}", pozMetrajId, calculatedMiktar);
                    }
                    return result;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating PozMetraj miktar for ID: {PozMetrajId}", pozMetrajId);
                return false;
            }
        }

        private bool CheckIsMinha(string aciklama)
        {
            if (string.IsNullOrWhiteSpace(aciklama))
                return false;

            return aciklama.ToLowerInvariant().Contains("minha");
        }
    }
}