using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Pozs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.IsGrubus;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozKitabis;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Pozs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class PozService : IPozService
    {
        private readonly IPozReadRepository _pozReadRepository;
        private readonly IPozWriteRepository _pozWriteRepository;
        private readonly IPozKitabiReadRepository _pozKitabiReadRepository;
        private readonly IPozKitabiWriteRepository _pozKitabiWriteRepository;
        private readonly IIsGrubuReadRepository _isGrubuReadRepository;
        private readonly IIsGrubuService _isGrubuService;

        public PozService(
            IPozReadRepository pozReadRepository,
            IPozWriteRepository pozWriteRepository,
            IPozKitabiReadRepository pozKitabiReadRepository,
            IPozKitabiWriteRepository pozKitabiWriteRepository,
            IIsGrubuReadRepository isGrubuReadRepository,
            IIsGrubuService isGrubuService)
        {
            _pozReadRepository = pozReadRepository;
            _pozWriteRepository = pozWriteRepository;
            _pozKitabiReadRepository = pozKitabiReadRepository;
            _pozKitabiWriteRepository = pozKitabiWriteRepository;
            _isGrubuReadRepository = isGrubuReadRepository;
            _isGrubuService = isGrubuService;
        }

        public async Task<List<PozKitabi>> GetPozKitabisAsync(CancellationToken cancellationToken)
        {
            try
            {
                var pozKitabis = await _pozKitabiReadRepository
                    .GetWhere(pk => pk.Durum == CommonStatus.Active)
                    .OrderBy(pk => pk.Ad)
                    .ToListAsync(cancellationToken);

                return pozKitabis;
            }
            catch
            {
                return new List<PozKitabi>();
            }
        }

        public async Task<(int totalCount, List<Poz> datas)> GetFilterAsync(
            PozFilterModel filterModel, CancellationToken cancellationToken)
        {
            try
            {
                var filteredQuery = _pozReadRepository.GetAll(false)
                    .Include(p => p.PozKitabi)
                    .Include(p => p.IsGrubu)
                    .Where(p => p.Durum == CommonStatus.Active);

                if (filterModel.PozKitabiId.HasValue && filterModel.PozKitabiId.Value > 0)
                {
                    filteredQuery = filteredQuery.Where(p => p.PozKitabiId == filterModel.PozKitabiId.Value);
                }

                if (filterModel.IsGrubuId.HasValue && filterModel.IsGrubuId.Value > 0)
                {
                    if (filterModel.IncludeChildGroups)
                    {
                        // Get all child groups
                        var allChildren = await _isGrubuService.GetAllChildrenRecursiveAsync(filterModel.IsGrubuId.Value, cancellationToken);
                        var allIds = allChildren.Select(x => x.Id).ToList();
                        allIds.Add(filterModel.IsGrubuId.Value);

                        filteredQuery = filteredQuery.Where(p => p.IsGrubuId.HasValue && allIds.Contains(p.IsGrubuId.Value));
                    }
                    else
                    {
                        filteredQuery = filteredQuery.Where(p => p.IsGrubuId == filterModel.IsGrubuId.Value);
                    }
                }

                if (!string.IsNullOrWhiteSpace(filterModel.Query))
                {
                    var query = filterModel.Query.ToLower();
                    filteredQuery = filteredQuery.Where(p =>
                        p.PozNo.ToLower().Contains(query) ||
                        p.Tanimi.ToLower().Contains(query) ||
                        (p.IsGrubu != null && p.IsGrubu.Ad.ToLower().Contains(query)) ||
                        (p.PozKitabi != null && p.PozKitabi.Ad.ToLower().Contains(query)));
                }

                var totalCount = await filteredQuery.CountAsync(cancellationToken);

                if (filterModel.Page <= 0) filterModel.Page = 1;
                if (filterModel.Size <= 0) filterModel.Size = 10;

                var datas = await filteredQuery
                    .Skip((filterModel.Page - 1) * filterModel.Size)
                    .Take(filterModel.Size)
                    .OrderBy(p => p.IsGrubu != null ? p.IsGrubu.FullPath : "")
                    .ThenBy(p => p.PozNo)
                    .ToListAsync(cancellationToken);

                return (totalCount, datas);
            }
            catch
            {
                return (0, new List<Poz>());
            }
        }

        public async Task<Poz> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var poz = await _pozReadRepository.GetWhere(p => p.Id == id)
                    .Include(p => p.PozKitabi)
                    .Include(p => p.IsGrubu)
                    .FirstOrDefaultAsync(cancellationToken);

                return poz;
            }
            catch
            {
                return null;
            }
        }

        public async Task<Poz> GetByKodAsync(string pozNo, long? pozKitabiId, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pozNo))
                    return null;

                var query = _pozReadRepository.GetAll(false)
                    .Include(p => p.PozKitabi)
                    .Include(p => p.IsGrubu)
                    .Where(p => p.Durum == CommonStatus.Active && p.PozNo == pozNo.Trim());

                // If pozKitabiId is provided, filter by it for more specific search
                if (pozKitabiId.HasValue && pozKitabiId.Value > 0)
                {
                    query = query.Where(p => p.PozKitabiId == pozKitabiId.Value);
                }

                // Get the first match, ordered by PozKitabi to get most recent if multiple exist
                var poz = await query
                    .OrderByDescending(p => p.PozKitabi.Yil)
                    .ThenByDescending(p => p.EklemeTarih)
                    .FirstOrDefaultAsync(cancellationToken);

                return poz;
            }
            catch
            {
                return null;
            }
        }

        public async Task<(bool result, long id)> CreateAsync(Poz model, CancellationToken cancellationToken)
        {
            try
            {
                // Validate that the poz kitabi exists
                var pozKitabi = await _pozKitabiReadRepository
                    .GetWhere(pk => pk.Id == model.PozKitabiId && pk.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (pozKitabi == null)
                    return (false, 0);

                // Validate IsGrubu if provided
                if (model.IsGrubuId.HasValue)
                {
                    var isGrubu = await _isGrubuReadRepository
                        .GetWhere(ig => ig.Id == model.IsGrubuId.Value && ig.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (isGrubu == null)
                        return (false, 0);
                }

                // Check if poz with same number already exists in this kitap
                var existingPoz = await _pozReadRepository
                    .GetWhere(p => p.PozKitabiId == model.PozKitabiId &&
                            p.PozNo == model.PozNo &&
                            p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingPoz != null)
                    return (false, 0);

                model.PozNo = model.PozNo?.Trim() ?? "";
                model.Tanimi = model.Tanimi?.Trim() ?? "";
                model.Durum = CommonStatus.Active;
                model.EklemeTarih = DateTime.Now;
                model.BirimFiyatTarihi = DateTime.Now;

                (bool result, Poz entity) = await _pozWriteRepository.InsertAsync(model, cancellationToken);

                if (result)
                {
                    await _pozWriteRepository.SaveAsync();
                    return (true, entity.Id);
                }

                return (false, 0);
            }
            catch
            {
                return (false, 0);
            }
        }

        public async Task<bool> UpdateAsync(Poz model, CancellationToken cancellationToken)
        {
            try
            {
                var existingPoz = await _pozReadRepository.GetWhere(p => p.Id == model.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingPoz == null)
                    return false;

                // Validate IsGrubu if provided
                if (model.IsGrubuId.HasValue)
                {
                    var isGrubu = await _isGrubuReadRepository
                        .GetWhere(ig => ig.Id == model.IsGrubuId.Value && ig.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (isGrubu == null)
                        return false;
                }

                // Check if poz number is being changed and if it conflicts with another poz
                if (existingPoz.PozNo != model.PozNo)
                {
                    var conflictingPoz = await _pozReadRepository
                        .GetWhere(p => p.PozKitabiId == model.PozKitabiId &&
                                p.PozNo == model.PozNo &&
                                p.Id != model.Id &&
                                p.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (conflictingPoz != null)
                        return false;
                }

                existingPoz.PozNo = model.PozNo?.Trim() ?? "";
                existingPoz.Tanimi = model.Tanimi?.Trim() ?? "";
                existingPoz.EnumBirim = model.EnumBirim;
                existingPoz.BirimFiyat = model.BirimFiyat;
                existingPoz.BirimFiyatTarihi = DateTime.Now;
                existingPoz.IsGrubuId = model.IsGrubuId;
                existingPoz.GuncellemeTarih = DateTime.Now;

                bool result = await _pozWriteRepository.UpdateAsync(existingPoz);

                if (result)
                    await _pozWriteRepository.SaveAsync();

                return result;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateBulkPricesAsync(long pozKitabiId, decimal oran, CancellationToken cancellationToken)
        {
            try
            {
                // Validate that the poz kitabi exists
                var pozKitabi = await _pozKitabiReadRepository
                    .GetWhere(pk => pk.Id == pozKitabiId && pk.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (pozKitabi == null)
                    return false;

                // Get all pozs in the kitap
                var pozlar = await _pozReadRepository
                    .GetWhere(p => p.PozKitabiId == pozKitabiId && p.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                if (!pozlar.Any())
                    return false;

                // Update prices
                foreach (var poz in pozlar)
                {
                    poz.BirimFiyat = poz.BirimFiyat * (1 + (oran / 100));
                    poz.BirimFiyatTarihi = DateTime.Now;
                    poz.GuncellemeTarih = DateTime.Now;

                    await _pozWriteRepository.UpdateAsync(poz);
                }

                await _pozWriteRepository.SaveAsync();

                // Update kitap date
                pozKitabi.GecerlilikTarihi = DateTime.Now;
                pozKitabi.GuncellemeTarih = DateTime.Now;

                await _pozKitabiWriteRepository.UpdateAsync(pozKitabi);
                await _pozKitabiWriteRepository.SaveAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<(bool result, long id)> CreatePozKitabiAsync(PozKitabi model, CancellationToken cancellationToken)
        {
            try
            {
                // Check if a pozKitabi with the same code already exists
                var existingPozKitabi = await _pozKitabiReadRepository
                    .GetWhere(pk => pk.Kod == model.Kod && pk.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingPozKitabi != null)
                    return (false, 0);

                model.Ad = model.Ad?.Trim() ?? "";
                model.Kod = model.Kod?.Trim() ?? "";
                model.Durum = CommonStatus.Active;
                model.EklemeTarih = DateTime.Now;

                if (model.GecerlilikTarihi == default)
                {
                    model.GecerlilikTarihi = DateTime.Now;
                }

                (bool result, PozKitabi entity) = await _pozKitabiWriteRepository.InsertAsync(model, cancellationToken);

                if (result)
                {
                    await _pozKitabiWriteRepository.SaveAsync();
                    return (true, entity.Id);
                }

                return (false, 0);
            }
            catch
            {
                return (false, 0);
            }
        }

        public async Task<bool> UpdatePozKitabiAsync(PozKitabi model, CancellationToken cancellationToken)
        {
            try
            {
                var existingPozKitabi = await _pozKitabiReadRepository
                    .GetWhere(pk => pk.Id == model.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingPozKitabi == null)
                    return false;

                // Check if code is being changed and if it conflicts with another kitap
                if (existingPozKitabi.Kod != model.Kod)
                {
                    var conflictingPozKitabi = await _pozKitabiReadRepository
                        .GetWhere(pk => pk.Kod == model.Kod &&
                                pk.Id != model.Id &&
                                pk.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (conflictingPozKitabi != null)
                        return false;
                }

                existingPozKitabi.Ad = model.Ad?.Trim() ?? "";
                existingPozKitabi.Kod = model.Kod?.Trim() ?? "";
                existingPozKitabi.Yil = model.Yil;
                existingPozKitabi.GecerlilikTarihi = model.GecerlilikTarihi;
                existingPozKitabi.GuncellemeTarih = DateTime.Now;

                bool result = await _pozKitabiWriteRepository.UpdateAsync(existingPozKitabi);

                if (result)
                    await _pozKitabiWriteRepository.SaveAsync();

                return result;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<Poz>> GetByIsGrubuIdAsync(long isGrubuId, bool includeChildren, CancellationToken cancellationToken)
        {
            try
            {
                if (!includeChildren)
                {
                    return await _pozReadRepository
                        .GetWhere(p => p.IsGrubuId == isGrubuId && p.Durum == CommonStatus.Active)
                        .Include(p => p.PozKitabi)
                        .Include(p => p.IsGrubu)
                        .OrderBy(p => p.PozNo)
                        .ToListAsync(cancellationToken);
                }

                var allChildren = await _isGrubuService.GetAllChildrenRecursiveAsync(isGrubuId, cancellationToken);
                var allIds = allChildren.Select(x => x.Id).ToList();
                allIds.Add(isGrubuId);

                return await _pozReadRepository
                    .GetWhere(p => p.IsGrubuId.HasValue && allIds.Contains(p.IsGrubuId.Value) && p.Durum == CommonStatus.Active)
                    .Include(p => p.PozKitabi)
                    .Include(p => p.IsGrubu)
                    .OrderBy(p => p.IsGrubu.FullPath)
                    .ThenBy(p => p.PozNo)
                    .ToListAsync(cancellationToken);
            }
            catch
            {
                return new List<Poz>();
            }
        }

        public async Task<bool> BulkUpdateIsGrubuAsync(List<long> pozIds, long? isGrubuId, CancellationToken cancellationToken)
        {
            try
            {
                // Validate IsGrubu if provided
                if (isGrubuId.HasValue)
                {
                    var isGrubu = await _isGrubuReadRepository
                        .GetWhere(ig => ig.Id == isGrubuId.Value && ig.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (isGrubu == null)
                        return false;
                }

                var pozlar = await _pozReadRepository
                    .GetWhere(p => pozIds.Contains(p.Id) && p.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                if (!pozlar.Any())
                    return false;

                foreach (var poz in pozlar)
                {
                    poz.IsGrubuId = isGrubuId;
                    poz.GuncellemeTarih = DateTime.Now;
                    await _pozWriteRepository.UpdateAsync(poz);
                }

                await _pozWriteRepository.SaveAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetCountByIsGrubuAsync(long isGrubuId, bool includeChildren, CancellationToken cancellationToken)
        {
            try
            {
                if (!includeChildren)
                {
                    return await _pozReadRepository
                        .GetWhere(p => p.IsGrubuId == isGrubuId && p.Durum == CommonStatus.Active)
                        .CountAsync(cancellationToken);
                }

                var allChildren = await _isGrubuService.GetAllChildrenRecursiveAsync(isGrubuId, cancellationToken);
                var allIds = allChildren.Select(x => x.Id).ToList();
                allIds.Add(isGrubuId);

                return await _pozReadRepository
                    .GetWhere(p => p.IsGrubuId.HasValue && allIds.Contains(p.IsGrubuId.Value) && p.Durum == CommonStatus.Active)
                    .CountAsync(cancellationToken);
            }
            catch
            {
                return 0;
            }
        }
    }
}