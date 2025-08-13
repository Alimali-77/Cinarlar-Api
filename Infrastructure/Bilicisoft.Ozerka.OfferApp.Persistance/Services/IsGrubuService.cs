// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Services\IsGrubuService.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.IsGrubus;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Pozs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Projes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class IsGrubuService : IIsGrubuService
    {
        private readonly IIsGrubuReadRepository _isGrubuReadRepository;
        private readonly IIsGrubuWriteRepository _isGrubuWriteRepository;
        private readonly IProjeReadRepository _projeReadRepository;
        private readonly IPozReadRepository _pozReadRepository;

        public IsGrubuService(
            IIsGrubuReadRepository isGrubuReadRepository,
            IIsGrubuWriteRepository isGrubuWriteRepository,
            IProjeReadRepository projeReadRepository,
            IPozReadRepository pozReadRepository)
        {
            _isGrubuReadRepository = isGrubuReadRepository;
            _isGrubuWriteRepository = isGrubuWriteRepository;
            _projeReadRepository = projeReadRepository;
            _pozReadRepository = pozReadRepository;
        }

        #region Basic CRUD Operations

        public async Task<(int totalCount, List<IsGrubu> datas)> GetFilterAsync(
            int page, int size, IsGrubuSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                var query = _isGrubuReadRepository.GetAll(false)
                    .Include(x => x.Proje)
                    .Include(x => x.Parent)
                    .Include(x => x.Pozs.Where(p => p.Durum == CommonStatus.Active))
                    .Where(x => x.Durum == CommonStatus.Active && x.ProjeId == searchModel.ProjeId);

                if (!string.IsNullOrWhiteSpace(searchModel.Query))
                {
                    var searchTerm = searchModel.Query.ToLower();
                    query = query.Where(x =>
                        x.Ad.ToLower().Contains(searchTerm) ||
                        x.Kod.ToLower().Contains(searchTerm) ||
                        x.Aciklama.ToLower().Contains(searchTerm));
                }

                if (searchModel.Seviye.HasValue)
                    query = query.Where(x => x.Seviye == searchModel.Seviye.Value);

                if (searchModel.ParentId.HasValue)
                {
                    if (searchModel.ParentId.Value == 0)
                        query = query.Where(x => x.ParentId == null);
                    else
                        query = query.Where(x => x.ParentId == searchModel.ParentId.Value);
                }

                if (searchModel.HasChildren.HasValue)
                    query = query.Where(x => x.HasChildren == searchModel.HasChildren.Value);

                if (searchModel.HasPoz.HasValue)
                {
                    if (searchModel.HasPoz.Value)
                        query = query.Where(x => x.Pozs.Any(p => p.Durum == CommonStatus.Active));
                    else
                        query = query.Where(x => !x.Pozs.Any(p => p.Durum == CommonStatus.Active));
                }

                var totalCount = await query.CountAsync(cancellationToken);

                if (page <= 0) page = 1;
                if (size <= 0) size = 10;

                var datas = await query
                    .OrderBy(x => x.FullPath)
                    .ThenBy(x => x.Sira)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToListAsync(cancellationToken);

                return (totalCount, datas);
            }
            catch
            {
                return (0, new List<IsGrubu>());
            }
        }

        public async Task<IsGrubu> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                return await _isGrubuReadRepository.GetWhere(x => x.Id == id && x.Durum == CommonStatus.Active)
                    .Include(x => x.Proje)
                    .Include(x => x.Parent)
                    .Include(x => x.Children.Where(c => c.Durum == CommonStatus.Active))
                    .FirstOrDefaultAsync(cancellationToken);
            }
            catch
            {
                return null;
            }
        }

        public async Task<(bool result, long id)> CreateAsync(IsGrubu model, CancellationToken cancellationToken)
        {
            try
            {
                var proje = await _projeReadRepository.GetWhere(p => p.Id == model.ProjeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null)
                    return (false, 0);

                if (model.ParentId.HasValue)
                {
                    var parent = await _isGrubuReadRepository.GetWhere(p => p.Id == model.ParentId.Value && p.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (parent == null || parent.ProjeId != model.ProjeId)
                        return (false, 0);

                    model.Seviye = parent.Seviye + 1;
                    parent.HasChildren = true;
                    await _isGrubuWriteRepository.UpdateAsync(parent);
                }
                else
                {
                    model.Seviye = 0;
                }

                model.Ad = model.Ad?.Trim() ?? "";
                model.Kod = model.Kod?.Trim() ?? "";
                model.Aciklama = model.Aciklama?.Trim() ?? "";
                model.Durum = CommonStatus.Active;
                model.EklemeTarih = DateTime.Now;
                model.HasChildren = false;

                await GenerateAndSetFullPathAsync(model, cancellationToken);

                var (result, entity) = await _isGrubuWriteRepository.InsertAsync(model, cancellationToken);

                if (result)
                {
                    await _isGrubuWriteRepository.SaveAsync();
                    return (true, entity.Id);
                }

                return (false, 0);
            }
            catch
            {
                return (false, 0);
            }
        }

        public async Task<bool> UpdateAsync(IsGrubu model, CancellationToken cancellationToken)
        {
            try
            {
                var existing = await _isGrubuReadRepository.GetWhere(x => x.Id == model.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existing == null)
                    return false;

                existing.Ad = model.Ad?.Trim() ?? "";
                existing.Kod = model.Kod?.Trim() ?? "";
                existing.Aciklama = model.Aciklama?.Trim() ?? "";
                existing.Sira = model.Sira;
                existing.GuncellemeTarih = DateTime.Now;

                await GenerateAndSetFullPathAsync(existing, cancellationToken);

                bool result = await _isGrubuWriteRepository.UpdateAsync(existing);

                if (result)
                {
                    await _isGrubuWriteRepository.SaveAsync();
                    await UpdateChildrenFullPathsAsync(existing.Id, cancellationToken);
                }

                return result;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var canDelete = await CanDeleteAsync(id, cancellationToken);
                if (!canDelete)
                    return false;

                var entity = await _isGrubuReadRepository.GetWhere(x => x.Id == id)
                    .Include(x => x.Children)
                    .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return false;

                entity.Durum = CommonStatus.Deactive;
                entity.GuncellemeTarih = DateTime.Now;

                if (entity.ParentId.HasValue)
                {
                    var siblingCount = await _isGrubuReadRepository
                        .GetWhere(x => x.ParentId == entity.ParentId && x.Id != id && x.Durum == CommonStatus.Active)
                        .CountAsync(cancellationToken);

                    if (siblingCount == 0)
                    {
                        var parent = await _isGrubuReadRepository.GetWhere(x => x.Id == entity.ParentId.Value)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (parent != null)
                        {
                            parent.HasChildren = false;
                            await _isGrubuWriteRepository.UpdateAsync(parent);
                        }
                    }
                }

                bool result = await _isGrubuWriteRepository.UpdateAsync(entity);

                if (result)
                    await _isGrubuWriteRepository.SaveAsync();

                return result;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Enhanced Tree Operations

        public async Task<List<IsGrubuEnhancedTreeVM>> GetEnhancedTreeByProjeIdAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                var allIsGrublari = await _isGrubuReadRepository
                    .GetWhere(x => x.ProjeId == projeId && x.Durum == CommonStatus.Active)
                    .OrderBy(x => x.FullPath)
                    .ThenBy(x => x.Sira)
                    .ToListAsync(cancellationToken);

                var pozCounts = new Dictionary<long, int>();
                var directPozCounts = new Dictionary<long, int>();

                foreach (var isGrubu in allIsGrublari)
                {
                    directPozCounts[isGrubu.Id] = await GetPozCountAsync(isGrubu.Id, false, cancellationToken);
                    pozCounts[isGrubu.Id] = await GetPozCountAsync(isGrubu.Id, true, cancellationToken);
                }

                return BuildEnhancedTree(allIsGrublari, null, pozCounts, directPozCounts);
            }
            catch
            {
                return new List<IsGrubuEnhancedTreeVM>();
            }
        }

        public async Task<List<IsGrubuTreeVM>> GetTreeByProjeIdAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                var allIsGrublari = await _isGrubuReadRepository
                    .GetWhere(x => x.ProjeId == projeId && x.Durum == CommonStatus.Active)
                    .OrderBy(x => x.FullPath)
                    .ThenBy(x => x.Sira)
                    .ToListAsync(cancellationToken);

                var pozCounts = new Dictionary<long, int>();
                foreach (var isGrubu in allIsGrublari)
                {
                    var count = await GetPozCountAsync(isGrubu.Id, false, cancellationToken);
                    pozCounts[isGrubu.Id] = count;
                }

                return BuildTree(allIsGrublari, null, pozCounts);
            }
            catch
            {
                return new List<IsGrubuTreeVM>();
            }
        }

        #endregion

        #region FIXED: Bulk Tree Operations

        public async Task<IsGrubuBulkOperationResponse> BulkCreateTreeAsync(IsGrubuBulkTreeCreateModel model, CancellationToken cancellationToken)
        {
            var response = new IsGrubuBulkOperationResponse();

            try
            {
                // Validate project exists
                var proje = await _projeReadRepository.GetWhere(p => p.Id == model.ProjeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Proje bulunamadı.";
                    response.Errors.Add("Geçersiz proje ID: " + model.ProjeId);
                    return response;
                }

                // Validate tree structure
                var validationResult = await ValidateTreeStructureAsync(model, cancellationToken);
                if (!validationResult.IsValid)
                {
                    response.IsSuccess = false;
                    response.Message = "Tree yapısı geçersiz.";
                    response.Errors.AddRange(validationResult.Errors.Select(e => e.Message));
                    return response;
                }

                // Clear existing if requested
                if (model.ReplaceExisting)
                {
                    var existingItems = await _isGrubuReadRepository.GetWhere(x => x.ProjeId == model.ProjeId && x.Durum == CommonStatus.Active)
                        .ToListAsync(cancellationToken);

                    foreach (var item in existingItems)
                    {
                        item.Durum = CommonStatus.Deactive;
                        item.GuncellemeTarih = DateTime.Now;
                        await _isGrubuWriteRepository.UpdateAsync(item);
                    }

                    await _isGrubuWriteRepository.SaveAsync();
                }

                // FIXED: Create entities level by level to handle parent-child relationships correctly
                var tempIdToRealIdMap = new Dictionary<string, long>();
                await CreateTreeLevelByLevelAsync(model.TreeNodes, model.ProjeId, null, 0, tempIdToRealIdMap, response, cancellationToken);

                if (response.ErrorCount > 0)
                {
                    response.IsSuccess = false;
                    response.Message = $"Oluşturma hatası: {response.ErrorCount} hata";
                    return response;
                }

                response.IsSuccess = true;
                response.Message = $"{response.SuccessCount} öğe başarıyla oluşturuldu.";
                response.ProcessedCount = response.SuccessCount + response.ErrorCount;
                response.TempIdToRealIdMap = tempIdToRealIdMap;

                return response;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Beklenmeyen bir hata oluştu: " + ex.Message;
                response.Errors.Add(ex.Message);
                return response;
            }
        }

        // FIXED: New method that creates entities level by level
        private async Task CreateTreeLevelByLevelAsync(
            List<IsGrubuTreeCreateNode> nodes,
            long projeId,
            long? parentId,
            int level,
            Dictionary<string, long> tempIdToRealIdMap,
            IsGrubuBulkOperationResponse response,
            CancellationToken cancellationToken)
        {
            if (nodes == null || !nodes.Any()) return;

            // Sort nodes by Sira for consistent ordering
            var sortedNodes = nodes.OrderBy(n => n.Sira).ToList();

            // Create current level entities
            foreach (var node in sortedNodes)
            {
                try
                {
                    var entity = new IsGrubu
                    {
                        ProjeId = projeId,
                        ParentId = parentId,
                        Ad = node.Ad?.Trim() ?? "",
                        Kod = node.Kod?.Trim() ?? "",
                        Aciklama = string.IsNullOrWhiteSpace(node.Aciklama) ? "" : node.Aciklama.Trim(),
                        Sira = node.Sira,
                        Seviye = level,
                        Durum = CommonStatus.Active,
                        EklemeTarih = DateTime.Now,
                        HasChildren = node.Children?.Any() == true
                    };

                    // Generate full path
                    if (parentId.HasValue)
                    {
                        var parent = await _isGrubuReadRepository.GetWhere(x => x.Id == parentId.Value)
                            .FirstOrDefaultAsync(cancellationToken);
                        if (parent != null)
                        {
                            entity.FullPath = string.IsNullOrEmpty(parent.FullPath)
                                ? entity.Kod.PadLeft(2, '0')
                                : $"{parent.FullPath}.{entity.Kod.PadLeft(2, '0')}";
                        }
                        else
                        {
                            entity.FullPath = entity.Kod.PadLeft(2, '0');
                        }
                    }
                    else
                    {
                        entity.FullPath = entity.Kod.PadLeft(2, '0');
                    }

                    // Save the entity immediately to get its ID
                    var (result, createdEntity) = await _isGrubuWriteRepository.InsertAsync(entity, cancellationToken);

                    if (result)
                    {
                        await _isGrubuWriteRepository.SaveAsync(); // Save immediately to get ID

                        // Map temp ID to real ID
                        tempIdToRealIdMap[node.TempId] = createdEntity.Id;
                        response.SuccessCount++;

                        // Update parent's HasChildren flag if needed
                        if (parentId.HasValue)
                        {
                            var parent = await _isGrubuReadRepository.GetWhere(x => x.Id == parentId.Value)
                                .FirstOrDefaultAsync(cancellationToken);
                            if (parent != null && !parent.HasChildren)
                            {
                                parent.HasChildren = true;
                                await _isGrubuWriteRepository.UpdateAsync(parent);
                                await _isGrubuWriteRepository.SaveAsync();
                            }
                        }

                        // Recursively create children with the new parent ID
                        if (node.Children?.Any() == true)
                        {
                            await CreateTreeLevelByLevelAsync(
                                node.Children,
                                projeId,
                                createdEntity.Id, // Use the real ID as parent
                                level + 1,
                                tempIdToRealIdMap,
                                response,
                                cancellationToken);
                        }
                    }
                    else
                    {
                        response.ErrorCount++;
                        response.Errors.Add($"'{node.Ad}' oluşturulamadı.");
                    }
                }
                catch (Exception ex)
                {
                    response.ErrorCount++;
                    response.Errors.Add($"'{node.Ad}' oluşturulurken hata: {ex.Message}");
                }
            }
        }

        // FIXED: New method that creates entities without immediate saving
        private async Task CreateTreeEntitiesRecursiveAsync(
            List<IsGrubuTreeCreateNode> nodes,
            long projeId,
            IsGrubu parentEntity,
            int level,
            List<IsGrubu> createdItems,
            Dictionary<string, IsGrubu> tempIdMap,
            IsGrubuBulkOperationResponse response,
            CancellationToken cancellationToken)
        {
            foreach (var node in nodes.OrderBy(n => n.Sira))
            {
                try
                {
                    var entity = new IsGrubu
                    {
                        ProjeId = projeId,
                        ParentId = parentEntity?.Id,
                        Ad = node.Ad?.Trim() ?? "",
                        Kod = node.Kod?.Trim() ?? "",
                        Aciklama = string.IsNullOrWhiteSpace(node.Aciklama) ? "" : node.Aciklama.Trim(), // FIXED: Handle null aciklama
                        Sira = node.Sira,
                        Seviye = level,
                        Durum = CommonStatus.Active,
                        EklemeTarih = DateTime.Now,
                        HasChildren = node.Children.Any()
                    };

                    // Generate initial full path
                    entity.FullPath = GenerateInitialFullPath(entity, parentEntity);

                    // Add to repository (but don't save yet)
                    var (result, createdEntity) = await _isGrubuWriteRepository.InsertAsync(entity, cancellationToken);

                    if (result)
                    {
                        createdItems.Add(createdEntity);
                        tempIdMap[node.TempId] = createdEntity;
                        response.SuccessCount++;

                        // Update parent's HasChildren flag if needed
                        if (parentEntity != null)
                        {
                            parentEntity.HasChildren = true;
                        }

                        // Create children recursively
                        if (node.Children.Any())
                        {
                            await CreateTreeEntitiesRecursiveAsync(
                                node.Children,
                                projeId,
                                createdEntity,
                                level + 1,
                                createdItems,
                                tempIdMap,
                                response,
                                cancellationToken);
                        }
                    }
                    else
                    {
                        response.ErrorCount++;
                        response.Errors.Add($"'{node.Ad}' oluşturulamadı.");
                    }
                }
                catch (Exception ex)
                {
                    response.ErrorCount++;
                    response.Errors.Add($"'{node.Ad}' oluşturulurken hata: {ex.Message}");
                }
            }
        }

        // FIXED: Method to update items after they have been saved and have real IDs
        private async Task UpdateCreatedItemsPostSaveAsync(List<IsGrubu> createdItems, CancellationToken cancellationToken)
        {
            foreach (var item in createdItems)
            {
                await GenerateAndSetFullPathAsync(item, cancellationToken);
                await _isGrubuWriteRepository.UpdateAsync(item);
            }
        }

        // Helper method to generate initial full path before saving
        private string GenerateInitialFullPath(IsGrubu entity, IsGrubu parentEntity)
        {
            if (parentEntity != null)
            {
                return string.IsNullOrEmpty(parentEntity.FullPath)
                    ? entity.Kod.PadLeft(2, '0')
                    : $"{parentEntity.FullPath}.{entity.Kod.PadLeft(2, '0')}";
            }
            else
            {
                return entity.Kod.PadLeft(2, '0');
            }
        }

        #endregion

        #region Other Bulk Operations (keeping existing implementation)

        public async Task<IsGrubuBulkOperationResponse> BulkMoveAsync(IsGrubuBulkMoveModel model, CancellationToken cancellationToken)
        {
            var response = new IsGrubuBulkOperationResponse();

            try
            {
                foreach (var moveOperation in model.MoveOperations)
                {
                    var success = await MoveAsync(moveOperation.Id, moveOperation.NewParentId, moveOperation.NewSira, cancellationToken);

                    if (success)
                        response.SuccessCount++;
                    else
                    {
                        response.ErrorCount++;
                        response.Errors.Add($"ID {moveOperation.Id} taşınamadı.");
                    }
                }

                response.ProcessedCount = response.SuccessCount + response.ErrorCount;
                response.IsSuccess = response.ErrorCount == 0;
                response.Message = response.IsSuccess
                    ? $"{response.SuccessCount} öğe başarıyla taşındı."
                    : $"{response.SuccessCount} başarılı, {response.ErrorCount} hatalı işlem.";

                return response;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Beklenmeyen bir hata oluştu.";
                response.Errors.Add(ex.Message);
                return response;
            }
        }

        public async Task<IsGrubuBulkOperationResponse> BulkDeleteAsync(IsGrubuBulkDeleteModel model, CancellationToken cancellationToken)
        {
            var response = new IsGrubuBulkOperationResponse();

            try
            {
                var itemsToDelete = model.IsGrubuIds.Distinct().ToList();

                if (model.DeleteRecursive)
                {
                    // Add all children to delete list
                    var allChildrenIds = new List<long>();
                    foreach (var id in itemsToDelete)
                    {
                        var children = await GetAllChildrenRecursiveAsync(id, cancellationToken);
                        allChildrenIds.AddRange(children.Select(c => c.Id));
                    }
                    itemsToDelete.AddRange(allChildrenIds);
                    itemsToDelete = itemsToDelete.Distinct().ToList();
                }

                foreach (var id in itemsToDelete)
                {
                    var success = await DeleteAsync(id, cancellationToken);

                    if (success)
                        response.SuccessCount++;
                    else
                    {
                        response.ErrorCount++;
                        response.Errors.Add($"ID {id} silinemedi.");
                    }
                }

                response.ProcessedCount = response.SuccessCount + response.ErrorCount;
                response.IsSuccess = response.ErrorCount == 0;
                response.Message = response.IsSuccess
                    ? $"{response.SuccessCount} öğe başarıyla silindi."
                    : $"{response.SuccessCount} başarılı, {response.ErrorCount} hatalı işlem.";

                return response;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Beklenmeyen bir hata oluştu.";
                response.Errors.Add(ex.Message);
                return response;
            }
        }

        public async Task<IsGrubuBulkOperationResponse> CloneTreeAsync(IsGrubuTreeCloneModel model, CancellationToken cancellationToken)
        {
            var response = new IsGrubuBulkOperationResponse();

            try
            {
                // Validate projects
                var sourceProje = await _projeReadRepository.GetWhere(p => p.Id == model.SourceProjeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);
                var targetProje = await _projeReadRepository.GetWhere(p => p.Id == model.TargetProjeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (sourceProje == null || targetProje == null)
                {
                    response.IsSuccess = false;
                    response.Message = "Kaynak veya hedef proje bulunamadı.";
                    return response;
                }

                // Get source tree
                var sourceItems = await _isGrubuReadRepository
                    .GetWhere(x => x.ProjeId == model.SourceProjeId && x.Durum == CommonStatus.Active)
                    .OrderBy(x => x.FullPath)
                    .ToListAsync(cancellationToken);

                if (model.SelectedIsGrubuIds.Any())
                {
                    // Filter selected items and their children
                    var selectedAndChildren = new List<IsGrubu>();
                    foreach (var selectedId in model.SelectedIsGrubuIds)
                    {
                        var item = sourceItems.FirstOrDefault(x => x.Id == selectedId);
                        if (item != null)
                        {
                            selectedAndChildren.Add(item);
                            var children = await GetAllChildrenRecursiveAsync(selectedId, cancellationToken);
                            selectedAndChildren.AddRange(children);
                        }
                    }
                    sourceItems = selectedAndChildren.Distinct().ToList();
                }

                // Convert to tree create model
                var treeCreateModel = new IsGrubuBulkTreeCreateModel
                {
                    ProjeId = model.TargetProjeId,
                    ReplaceExisting = model.ReplaceExisting,
                    TreeNodes = ConvertToTreeCreateNodes(sourceItems)
                };

                // Create in target project
                var createResponse = await BulkCreateTreeAsync(treeCreateModel, cancellationToken);

                response.IsSuccess = createResponse.IsSuccess;
                response.Message = $"Kopyalama işlemi: {createResponse.Message}";
                response.SuccessCount = createResponse.SuccessCount;
                response.ErrorCount = createResponse.ErrorCount;
                response.ProcessedCount = createResponse.ProcessedCount;
                response.Errors = createResponse.Errors;
                response.Warnings = createResponse.Warnings;

                return response;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Beklenmeyen bir hata oluştu.";
                response.Errors.Add(ex.Message);
                return response;
            }
        }

        #endregion

        #region Tree Validation (FIXED: Remove aciklama requirement)

        public async Task<IsGrubuTreeValidationResult> ValidateTreeStructureAsync(IsGrubuBulkTreeCreateModel model, CancellationToken cancellationToken)
        {
            var result = new IsGrubuTreeValidationResult { IsValid = true };

            try
            {
                var allNodes = FlattenTreeNodes(model.TreeNodes);
                var kodSet = new HashSet<string>();

                // Check for duplicate codes
                foreach (var node in allNodes)
                {
                    if (string.IsNullOrWhiteSpace(node.Ad))
                    {
                        result.Errors.Add(new IsGrubuTreeValidationError
                        {
                            ErrorCode = "EMPTY_NAME",
                            Message = "İş grubu adı boş olamaz.",
                            TempId = node.TempId,
                            FieldName = "Ad"
                        });
                    }

                    if (string.IsNullOrWhiteSpace(node.Kod))
                    {
                        result.Errors.Add(new IsGrubuTreeValidationError
                        {
                            ErrorCode = "EMPTY_CODE",
                            Message = "İş grubu kodu boş olamaz.",
                            TempId = node.TempId,
                            FieldName = "Kod"
                        });
                    }
                    else
                    {
                        if (kodSet.Contains(node.Kod.ToUpper()))
                        {
                            result.Errors.Add(new IsGrubuTreeValidationError
                            {
                                ErrorCode = "DUPLICATE_CODE",
                                Message = $"Kod '{node.Kod}' tekrarlanıyor.",
                                TempId = node.TempId,
                                FieldName = "Kod"
                            });
                        }
                        else
                        {
                            kodSet.Add(node.Kod.ToUpper());
                        }

                        // Check if code exists in project
                        if (model.ValidateKodUniqueness)
                        {
                            var exists = await _isGrubuReadRepository
                                .GetWhere(x => x.ProjeId == model.ProjeId && x.Kod.ToUpper() == node.Kod.ToUpper() && x.Durum == CommonStatus.Active)
                                .AnyAsync(cancellationToken);

                            if (exists)
                            {
                                result.Warnings.Add(new IsGrubuTreeValidationWarning
                                {
                                    WarningCode = "CODE_EXISTS",
                                    Message = $"Kod '{node.Kod}' projede zaten mevcut.",
                                    TempId = node.TempId
                                });
                            }
                        }
                    }

                    // REMOVED: Aciklama validation - it's optional now
                }

                result.IsValid = !result.Errors.Any();
                return result;
            }
            catch
            {
                result.IsValid = false;
                result.Errors.Add(new IsGrubuTreeValidationError
                {
                    ErrorCode = "VALIDATION_ERROR",
                    Message = "Doğrulama sırasında hata oluştu."
                });
                return result;
            }
        }

        #endregion

        #region Template Operations (keeping existing)

        public async Task<List<IsGrubuEnhancedTemplateModel>> GetAvailableTemplatesAsync(CancellationToken cancellationToken)
        {
            try
            {
                var templates = new List<IsGrubuEnhancedTemplateModel>();

                // Standard Construction Template
                templates.Add(new IsGrubuEnhancedTemplateModel
                {
                    TemplateName = "Standard İnşaat Projesi",
                    Description = "Genel inşaat projeleri için standart iş grupları",
                    Category = "İnşaat",
                    CreatedDate = DateTime.Now,
                    EstimatedItemCount = 25,
                    TreeStructure = new List<IsGrubuTreeCreateNode>
                    {
                        new IsGrubuTreeCreateNode
                        {
                            Ad = "İnşaat İmalatları",
                            Kod = "01",
                            Aciklama = "Genel inşaat imalatları",
                            Sira = 1,
                            Children = new List<IsGrubuTreeCreateNode>
                            {
                                new IsGrubuTreeCreateNode { Ad = "Kazı İşleri", Kod = "0101", Sira = 1 },
                                new IsGrubuTreeCreateNode { Ad = "Beton İşleri", Kod = "0102", Sira = 2 },
                                new IsGrubuTreeCreateNode { Ad = "Çelik İşleri", Kod = "0103", Sira = 3 },
                                new IsGrubuTreeCreateNode { Ad = "Duvar İşleri", Kod = "0104", Sira = 4 },
                                new IsGrubuTreeCreateNode { Ad = "Çatı İşleri", Kod = "0105", Sira = 5 },
                                new IsGrubuTreeCreateNode { Ad = "İç Mimari", Kod = "0106", Sira = 6 }
                            }
                        },
                        new IsGrubuTreeCreateNode
                        {
                            Ad = "Mekanik İmalatlar",
                            Kod = "02",
                            Aciklama = "Mekanik tesisat imalatları",
                            Sira = 2,
                            Children = new List<IsGrubuTreeCreateNode>
                            {
                                new IsGrubuTreeCreateNode { Ad = "Isıtma Sistemi", Kod = "0201", Sira = 1 },
                                new IsGrubuTreeCreateNode { Ad = "Soğutma Sistemi", Kod = "0202", Sira = 2 },
                                new IsGrubuTreeCreateNode { Ad = "Havalandırma", Kod = "0203", Sira = 3 },
                                new IsGrubuTreeCreateNode { Ad = "Su Tesisatı", Kod = "0204", Sira = 4 },
                                new IsGrubuTreeCreateNode { Ad = "Kanalizasyon", Kod = "0205", Sira = 5 }
                            }
                        },
                        new IsGrubuTreeCreateNode
                        {
                            Ad = "Elektrik İmalatları",
                            Kod = "03",
                            Aciklama = "Elektrik tesisat imalatları",
                            Sira = 3,
                            Children = new List<IsGrubuTreeCreateNode>
                            {
                                new IsGrubuTreeCreateNode { Ad = "Güç Sistemleri", Kod = "0301", Sira = 1 },
                                new IsGrubuTreeCreateNode { Ad = "Aydınlatma", Kod = "0302", Sira = 2 },
                                new IsGrubuTreeCreateNode { Ad = "Zayıf Akım", Kod = "0303", Sira = 3 },
                                new IsGrubuTreeCreateNode { Ad = "Güvenlik Sistemleri", Kod = "0304", Sira = 4 }
                            }
                        },
                        new IsGrubuTreeCreateNode
                        {
                            Ad = "Altyapı İmalatları",
                            Kod = "04",
                            Aciklama = "Altyapı imalatları",
                            Sira = 4,
                            Children = new List<IsGrubuTreeCreateNode>
                            {
                                new IsGrubuTreeCreateNode { Ad = "Yol İşleri", Kod = "0401", Sira = 1 },
                                new IsGrubuTreeCreateNode { Ad = "Drenaj", Kod = "0402", Sira = 2 },
                                new IsGrubuTreeCreateNode { Ad = "Peyzaj", Kod = "0403", Sira = 3 }
                            }
                        }
                    }
                });

                // Simple Office Building Template
                templates.Add(new IsGrubuEnhancedTemplateModel
                {
                    TemplateName = "Ofis Binası",
                    Description = "Ofis binası projeleri için iş grupları",
                    Category = "İnşaat",
                    CreatedDate = DateTime.Now,
                    EstimatedItemCount = 15,
                    TreeStructure = new List<IsGrubuTreeCreateNode>
                    {
                        new IsGrubuTreeCreateNode
                        {
                            Ad = "Yapısal İşler",
                            Kod = "01",
                            Sira = 1,
                            Children = new List<IsGrubuTreeCreateNode>
                            {
                                new IsGrubuTreeCreateNode { Ad = "Temel İşleri", Kod = "0101", Sira = 1 },
                                new IsGrubuTreeCreateNode { Ad = "Kolon-Kiriş", Kod = "0102", Sira = 2 },
                                new IsGrubuTreeCreateNode { Ad = "Döşeme", Kod = "0103", Sira = 3 }
                            }
                        },
                        new IsGrubuTreeCreateNode
                        {
                            Ad = "Mimari İşler",
                            Kod = "02",
                            Sira = 2,
                            Children = new List<IsGrubuTreeCreateNode>
                            {
                                new IsGrubuTreeCreateNode { Ad = "Duvar İşleri", Kod = "0201", Sira = 1 },
                                new IsGrubuTreeCreateNode { Ad = "Döşeme Kaplamaları", Kod = "0202", Sira = 2 },
                                new IsGrubuTreeCreateNode { Ad = "Boyama İşleri", Kod = "0203", Sira = 3 }
                            }
                        },
                        new IsGrubuTreeCreateNode
                        {
                            Ad = "Tesisat İşleri",
                            Kod = "03",
                            Sira = 3,
                            Children = new List<IsGrubuTreeCreateNode>
                            {
                                new IsGrubuTreeCreateNode { Ad = "Elektrik", Kod = "0301", Sira = 1 },
                                new IsGrubuTreeCreateNode { Ad = "Sıhhi Tesisat", Kod = "0302", Sira = 2 },
                                new IsGrubuTreeCreateNode { Ad = "İklimlendirme", Kod = "0303", Sira = 3 }
                            }
                        }
                    }
                });

                return templates;
            }
            catch
            {
                return new List<IsGrubuEnhancedTemplateModel>();
            }
        }

        public async Task<bool> CreateFromTemplateAsync(long projeId, string templateName, CancellationToken cancellationToken)
        {
            try
            {
                var templates = await GetAvailableTemplatesAsync(cancellationToken);
                var template = templates.FirstOrDefault(t => t.TemplateName == templateName);

                if (template == null)
                    return false;

                var bulkModel = new IsGrubuBulkTreeCreateModel
                {
                    ProjeId = projeId,
                    TreeNodes = template.TreeStructure,
                    ReplaceExisting = false,
                    ValidateKodUniqueness = true
                };

                var result = await BulkCreateTreeAsync(bulkModel, cancellationToken);
                return result.IsSuccess;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SaveAsTemplateAsync(long projeId, string templateName, string description, string category, CancellationToken cancellationToken)
        {
            try
            {
                // This would typically save to a template storage system
                // For now, we'll just validate that the project has items to save
                var items = await GetByProjeIdAsync(projeId, cancellationToken);
                return items.Any();
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Import/Export Operations (keeping existing)

        public async Task<IsGrubuTreeExportModel> ExportTreeAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                var proje = await _projeReadRepository.GetWhere(p => p.Id == projeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null)
                    return null;

                var items = await GetByProjeIdAsync(projeId, cancellationToken);
                var statistics = await GetStatisticsAsync(projeId, cancellationToken);

                return new IsGrubuTreeExportModel
                {
                    ProjeId = projeId,
                    ProjeAdi = proje.ProjeAdi ?? "",
                    ExportDate = DateTime.Now,
                    TreeStructure = ConvertToTreeCreateNodes(items),
                    Statistics = statistics
                };
            }
            catch
            {
                return null;
            }
        }

        public async Task<IsGrubuBulkOperationResponse> ImportTreeAsync(IsGrubuTreeImportModel model, CancellationToken cancellationToken)
        {
            try
            {
                var bulkModel = new IsGrubuBulkTreeCreateModel
                {
                    ProjeId = model.TargetProjeId,
                    TreeNodes = model.TreeStructure,
                    ReplaceExisting = model.ReplaceExisting,
                    ValidateKodUniqueness = model.ValidateBeforeImport
                };

                if (model.ValidateBeforeImport)
                {
                    var validationResult = await ValidateTreeStructureAsync(bulkModel, cancellationToken);
                    if (!validationResult.IsValid)
                    {
                        return new IsGrubuBulkOperationResponse
                        {
                            IsSuccess = false,
                            Message = "Import validation failed",
                            Errors = validationResult.Errors.Select(e => e.Message).ToList()
                        };
                    }
                }

                return await BulkCreateTreeAsync(bulkModel, cancellationToken);
            }
            catch (Exception ex)
            {
                return new IsGrubuBulkOperationResponse
                {
                    IsSuccess = false,
                    Message = "Import failed",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        #endregion

        #region Search Operations (keeping existing)

        public async Task<List<IsGrubuEnhancedTreeVM>> SearchTreeAsync(IsGrubuTreeSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                var query = _isGrubuReadRepository.GetAll(false)
                    .Include(x => x.Parent)
                    .Where(x => x.Durum == CommonStatus.Active && x.ProjeId == searchModel.ProjeId);

                if (!string.IsNullOrWhiteSpace(searchModel.Query))
                {
                    var searchTerm = searchModel.Query.ToLower();
                    query = query.Where(x =>
                        x.Ad.ToLower().Contains(searchTerm) ||
                        x.Kod.ToLower().Contains(searchTerm) ||
                        x.Aciklama.ToLower().Contains(searchTerm) ||
                        x.FullPath.ToLower().Contains(searchTerm));
                }

                if (searchModel.Seviye.HasValue)
                    query = query.Where(x => x.Seviye == searchModel.Seviye.Value);

                if (searchModel.ParentId.HasValue)
                    query = query.Where(x => x.ParentId == searchModel.ParentId.Value);

                if (searchModel.HasChildren.HasValue)
                    query = query.Where(x => x.HasChildren == searchModel.HasChildren.Value);

                if (searchModel.KodFilters.Any())
                {
                    query = query.Where(x => searchModel.KodFilters.Any(filter => x.Kod.Contains(filter)));
                }

                var matchedItems = await query.ToListAsync(cancellationToken);

                // If search in children is enabled, include parent chains
                if (searchModel.SearchInChildren && matchedItems.Any())
                {
                    var allParentIds = new HashSet<long>();
                    foreach (var item in matchedItems)
                    {
                        var parentChain = await GetParentChainAsync(item.Id, cancellationToken);
                        foreach (var parent in parentChain)
                        {
                            allParentIds.Add(parent.Id);
                        }
                    }

                    var allParents = await _isGrubuReadRepository
                        .GetWhere(x => allParentIds.Contains(x.Id) && x.Durum == CommonStatus.Active)
                        .ToListAsync(cancellationToken);

                    matchedItems.AddRange(allParents);
                    matchedItems = matchedItems.Distinct().ToList();
                }

                var pozCounts = new Dictionary<long, int>();
                var directPozCounts = new Dictionary<long, int>();

                foreach (var item in matchedItems)
                {
                    directPozCounts[item.Id] = await GetPozCountAsync(item.Id, false, cancellationToken);
                    pozCounts[item.Id] = await GetPozCountAsync(item.Id, true, cancellationToken);
                }

                return BuildEnhancedTree(matchedItems, null, pozCounts, directPozCounts);
            }
            catch
            {
                return new List<IsGrubuEnhancedTreeVM>();
            }
        }

        #endregion

        #region Existing Methods (keeping for backward compatibility)

        // ... (keeping all existing methods unchanged)
        // I'll include the key ones here:

        public async Task<List<IsGrubuDropdownVM>> GetDropdownByProjeIdAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                var isGrublari = await _isGrubuReadRepository
                    .GetWhere(x => x.ProjeId == projeId && x.Durum == CommonStatus.Active)
                    .OrderBy(x => x.FullPath)
                    .ThenBy(x => x.Sira)
                    .ToListAsync(cancellationToken);

                return isGrublari.Select(x => new IsGrubuDropdownVM
                {
                    Id = x.Id,
                    Ad = x.Ad,
                    Kod = x.Kod,
                    FullPath = x.FullPath,
                    Seviye = x.Seviye,
                    HasChildren = x.HasChildren
                }).ToList();
            }
            catch
            {
                return new List<IsGrubuDropdownVM>();
            }
        }

        public async Task<List<IsGrubu>> GetByProjeIdAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                return await _isGrubuReadRepository
                    .GetWhere(x => x.ProjeId == projeId && x.Durum == CommonStatus.Active)
                    .Include(x => x.Parent)
                    .OrderBy(x => x.FullPath)
                    .ThenBy(x => x.Sira)
                    .ToListAsync(cancellationToken);
            }
            catch
            {
                return new List<IsGrubu>();
            }
        }

        public async Task<List<IsGrubu>> GetChildrenAsync(long parentId, CancellationToken cancellationToken)
        {
            try
            {
                return await _isGrubuReadRepository
                    .GetWhere(x => x.ParentId == parentId && x.Durum == CommonStatus.Active)
                    .OrderBy(x => x.Sira)
                    .ToListAsync(cancellationToken);
            }
            catch
            {
                return new List<IsGrubu>();
            }
        }

        public async Task<List<IsGrubu>> GetAllChildrenRecursiveAsync(long parentId, CancellationToken cancellationToken)
        {
            try
            {
                var result = new List<IsGrubu>();
                var directChildren = await GetChildrenAsync(parentId, cancellationToken);

                result.AddRange(directChildren);

                foreach (var child in directChildren)
                {
                    var grandChildren = await GetAllChildrenRecursiveAsync(child.Id, cancellationToken);
                    result.AddRange(grandChildren);
                }

                return result;
            }
            catch
            {
                return new List<IsGrubu>();
            }
        }

        public async Task<List<IsGrubu>> GetParentChainAsync(long isGrubuId, CancellationToken cancellationToken)
        {
            try
            {
                var result = new List<IsGrubu>();
                var current = await GetByIdAsync(isGrubuId, cancellationToken);

                while (current != null)
                {
                    result.Insert(0, current);
                    if (current.ParentId.HasValue)
                    {
                        current = await GetByIdAsync(current.ParentId.Value, cancellationToken);
                    }
                    else
                    {
                        break;
                    }
                }

                return result;
            }
            catch
            {
                return new List<IsGrubu>();
            }
        }

        public async Task<bool> MoveAsync(long id, long? newParentId, int newSira, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _isGrubuReadRepository.GetWhere(x => x.Id == id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (entity == null)
                    return false;

                if (newParentId.HasValue)
                {
                    var newParent = await _isGrubuReadRepository.GetWhere(x => x.Id == newParentId.Value)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (newParent == null || newParent.ProjeId != entity.ProjeId)
                        return false;

                    var children = await GetAllChildrenRecursiveAsync(id, cancellationToken);
                    if (children.Any(c => c.Id == newParentId.Value))
                        return false;

                    entity.Seviye = newParent.Seviye + 1;
                    newParent.HasChildren = true;
                    await _isGrubuWriteRepository.UpdateAsync(newParent);
                }
                else
                {
                    entity.Seviye = 0;
                }

                if (entity.ParentId.HasValue)
                {
                    var siblingCount = await _isGrubuReadRepository
                        .GetWhere(x => x.ParentId == entity.ParentId && x.Id != id && x.Durum == CommonStatus.Active)
                        .CountAsync(cancellationToken);

                    if (siblingCount == 0)
                    {
                        var oldParent = await _isGrubuReadRepository.GetWhere(x => x.Id == entity.ParentId.Value)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (oldParent != null)
                        {
                            oldParent.HasChildren = false;
                            await _isGrubuWriteRepository.UpdateAsync(oldParent);
                        }
                    }
                }

                entity.ParentId = newParentId;
                entity.Sira = newSira;
                entity.GuncellemeTarih = DateTime.Now;

                await GenerateAndSetFullPathAsync(entity, cancellationToken);

                bool result = await _isGrubuWriteRepository.UpdateAsync(entity);

                if (result)
                {
                    await _isGrubuWriteRepository.SaveAsync();
                    await UpdateChildrenFullPathsAsync(id, cancellationToken);
                }

                return result;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateHierarchyAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                var allIsGrublari = await _isGrubuReadRepository
                    .GetWhere(x => x.ProjeId == projeId && x.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                foreach (var isGrubu in allIsGrublari)
                {
                    await GenerateAndSetFullPathAsync(isGrubu, cancellationToken);
                    await _isGrubuWriteRepository.UpdateAsync(isGrubu);
                }

                await _isGrubuWriteRepository.SaveAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GenerateFullPathAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var parentChain = await GetParentChainAsync(id, cancellationToken);
                return string.Join(".", parentChain.Select(x => x.Kod.PadLeft(2, '0')));
            }
            catch
            {
                return "";
            }
        }

        public async Task<bool> ValidateHierarchyAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                var allIsGrublari = await _isGrubuReadRepository
                    .GetWhere(x => x.ProjeId == projeId && x.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                foreach (var isGrubu in allIsGrublari.Where(x => x.ParentId.HasValue))
                {
                    var parentExists = allIsGrublari.Any(p => p.Id == isGrubu.ParentId.Value);
                    if (!parentExists)
                        return false;
                }

                foreach (var isGrubu in allIsGrublari)
                {
                    var visited = new HashSet<long>();
                    var current = isGrubu;

                    while (current?.ParentId.HasValue == true)
                    {
                        if (visited.Contains(current.ParentId.Value))
                            return false;

                        visited.Add(current.Id);
                        current = allIsGrublari.FirstOrDefault(x => x.Id == current.ParentId.Value);
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IsGrubuStatisticsVM> GetStatisticsAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                var allIsGrublari = await _isGrubuReadRepository
                    .GetWhere(x => x.ProjeId == projeId && x.Durum == CommonStatus.Active)
                    .ToListAsync(cancellationToken);

                var stats = new IsGrubuStatisticsVM
                {
                    ToplamIsGrubuSayisi = allIsGrublari.Count,
                    RootSeviyesiSayisi = allIsGrublari.Count(x => x.Seviye == 0),
                    MaxSeviye = allIsGrublari.Any() ? allIsGrublari.Max(x => x.Seviye) : 0
                };

                var pozCounts = new Dictionary<long, int>();
                var totalPozCount = 0;

                foreach (var isGrubu in allIsGrublari)
                {
                    var count = await GetPozCountAsync(isGrubu.Id, false, cancellationToken);
                    pozCounts[isGrubu.Id] = count;
                    totalPozCount += count;
                }

                stats.ToplamPozSayisi = totalPozCount;
                stats.PozAtanmamisIsGrubuSayisi = allIsGrublari.Count(x => !pozCounts.ContainsKey(x.Id) || pozCounts[x.Id] == 0);

                var levelGroups = allIsGrublari.GroupBy(x => x.Seviye);
                foreach (var levelGroup in levelGroups)
                {
                    var levelStat = new IsGrubuLevelStatVM
                    {
                        Seviye = levelGroup.Key,
                        IsGrubuSayisi = levelGroup.Count(),
                        PozSayisi = levelGroup.Sum(x => pozCounts.ContainsKey(x.Id) ? pozCounts[x.Id] : 0)
                    };

                    stats.SeviyelereGoreStats.Add(levelStat);
                }

                return stats;
            }
            catch
            {
                return new IsGrubuStatisticsVM();
            }
        }

        public async Task<bool> CanDeleteAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var hasChildren = await _isGrubuReadRepository
                    .GetWhere(x => x.ParentId == id && x.Durum == CommonStatus.Active)
                    .AnyAsync(cancellationToken);

                if (hasChildren)
                    return false;

                var hasPozs = await _pozReadRepository
                    .GetWhere(x => x.IsGrubuId == id && x.Durum == CommonStatus.Active)
                    .AnyAsync(cancellationToken);

                return !hasPozs;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetPozCountAsync(long isGrubuId, bool includeChildren, CancellationToken cancellationToken)
        {
            try
            {
                if (!includeChildren)
                {
                    return await _pozReadRepository
                        .GetWhere(x => x.IsGrubuId == isGrubuId && x.Durum == CommonStatus.Active)
                        .CountAsync(cancellationToken);
                }

                var allChildren = await GetAllChildrenRecursiveAsync(isGrubuId, cancellationToken);
                var allIds = allChildren.Select(x => x.Id).ToList();
                allIds.Add(isGrubuId);

                return await _pozReadRepository
                    .GetWhere(x => allIds.Contains(x.IsGrubuId ?? 0) && x.Durum == CommonStatus.Active)
                    .CountAsync(cancellationToken);
            }
            catch
            {
                return 0;
            }
        }

        public async Task<List<IsGrubu>> SearchAsync(IsGrubuSearchModel searchModel, CancellationToken cancellationToken)
        {
            try
            {
                var query = _isGrubuReadRepository.GetAll(false)
                    .Include(x => x.Parent)
                    .Where(x => x.Durum == CommonStatus.Active && x.ProjeId == searchModel.ProjeId);

                if (!string.IsNullOrWhiteSpace(searchModel.Query))
                {
                    var searchTerm = searchModel.Query.ToLower();
                    query = query.Where(x =>
                        x.Ad.ToLower().Contains(searchTerm) ||
                        x.Kod.ToLower().Contains(searchTerm) ||
                        x.Aciklama.ToLower().Contains(searchTerm) ||
                        x.FullPath.ToLower().Contains(searchTerm));
                }

                if (searchModel.Seviye.HasValue)
                    query = query.Where(x => x.Seviye == searchModel.Seviye.Value);

                if (searchModel.ParentId.HasValue)
                    query = query.Where(x => x.ParentId == searchModel.ParentId.Value);

                if (searchModel.HasChildren.HasValue)
                    query = query.Where(x => x.HasChildren == searchModel.HasChildren.Value);

                if (searchModel.HasPoz.HasValue)
                {
                    if (searchModel.HasPoz.Value)
                        query = query.Where(x => x.Pozs.Any(p => p.Durum == CommonStatus.Active));
                    else
                        query = query.Where(x => !x.Pozs.Any(p => p.Durum == CommonStatus.Active));
                }

                return await query
                    .OrderBy(x => x.FullPath)
                    .ThenBy(x => x.Sira)
                    .ToListAsync(cancellationToken);
            }
            catch
            {
                return new List<IsGrubu>();
            }
        }

        public async Task<List<IsGrubu>> GetByLevelAsync(long projeId, int level, CancellationToken cancellationToken)
        {
            try
            {
                return await _isGrubuReadRepository
                    .GetWhere(x => x.ProjeId == projeId && x.Seviye == level && x.Durum == CommonStatus.Active)
                    .Include(x => x.Parent)
                    .OrderBy(x => x.FullPath)
                    .ThenBy(x => x.Sira)
                    .ToListAsync(cancellationToken);
            }
            catch
            {
                return new List<IsGrubu>();
            }
        }

        #endregion

        #region Private Helper Methods

        private List<IsGrubuEnhancedTreeVM> BuildEnhancedTree(
            List<IsGrubu> allItems,
            long? parentId,
            Dictionary<long, int> pozCounts,
            Dictionary<long, int> directPozCounts)
        {
            return allItems
                .Where(x => x.ParentId == parentId)
                .OrderBy(x => x.Sira)
                .Select(x => new IsGrubuEnhancedTreeVM
                {
                    Id = x.Id,
                    ProjeId = x.ProjeId,
                    ParentId = x.ParentId,
                    Ad = x.Ad,
                    Kod = x.Kod,
                    Aciklama = x.Aciklama,
                    Seviye = x.Seviye,
                    Sira = x.Sira,
                    FullPath = x.FullPath,
                    HasChildren = x.HasChildren,
                    PozSayisi = pozCounts.ContainsKey(x.Id) ? pozCounts[x.Id] : 0,
                    DirectPozSayisi = directPozCounts.ContainsKey(x.Id) ? directPozCounts[x.Id] : 0,
                    TotalChildrenCount = allItems.Count(c => c.ParentId == x.Id),
                    EklemeTarih = x.EklemeTarih,
                    CanEdit = true,
                    CanDelete = !x.HasChildren && (!pozCounts.ContainsKey(x.Id) || pozCounts[x.Id] == 0),
                    CanAddChild = true,
                    Children = BuildEnhancedTree(allItems, x.Id, pozCounts, directPozCounts)
                })
                .ToList();
        }

        private List<IsGrubuTreeVM> BuildTree(List<IsGrubu> allItems, long? parentId, Dictionary<long, int> pozCounts)
        {
            return allItems
                .Where(x => x.ParentId == parentId)
                .OrderBy(x => x.Sira)
                .Select(x => new IsGrubuTreeVM
                {
                    Id = x.Id,
                    ProjeId = x.ProjeId,
                    ParentId = x.ParentId,
                    Ad = x.Ad,
                    Kod = x.Kod,
                    Aciklama = x.Aciklama,
                    Seviye = x.Seviye,
                    Sira = x.Sira,
                    FullPath = x.FullPath,
                    HasChildren = x.HasChildren,
                    PozSayisi = pozCounts.ContainsKey(x.Id) ? pozCounts[x.Id] : 0,
                    Children = BuildTree(allItems, x.Id, pozCounts)
                })
                .ToList();
        }

        private List<IsGrubuTreeCreateNode> FlattenTreeNodes(List<IsGrubuTreeCreateNode> nodes)
        {
            var result = new List<IsGrubuTreeCreateNode>();

            foreach (var node in nodes)
            {
                result.Add(node);
                if (node.Children.Any())
                {
                    result.AddRange(FlattenTreeNodes(node.Children));
                }
            }

            return result;
        }

        private List<IsGrubuTreeCreateNode> ConvertToTreeCreateNodes(List<IsGrubu> items)
        {
            var itemDict = items.ToDictionary(x => x.Id, x => x);
            var result = new List<IsGrubuTreeCreateNode>();

            foreach (var item in items.Where(x => x.ParentId == null).OrderBy(x => x.Sira))
            {
                result.Add(ConvertToTreeCreateNode(item, items));
            }

            return result;
        }

        private IsGrubuTreeCreateNode ConvertToTreeCreateNode(IsGrubu item, List<IsGrubu> allItems)
        {
            var node = new IsGrubuTreeCreateNode
            {
                Ad = item.Ad,
                Kod = item.Kod,
                Aciklama = item.Aciklama,
                Sira = item.Sira,
                TempId = Guid.NewGuid().ToString()
            };

            var children = allItems.Where(x => x.ParentId == item.Id).OrderBy(x => x.Sira);
            foreach (var child in children)
            {
                node.Children.Add(ConvertToTreeCreateNode(child, allItems));
            }

            return node;
        }

        private async Task GenerateAndSetFullPathAsync(IsGrubu entity, CancellationToken cancellationToken)
        {
            try
            {
                if (entity.ParentId.HasValue)
                {
                    var parent = await _isGrubuReadRepository.GetWhere(x => x.Id == entity.ParentId.Value)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (parent != null)
                    {
                        entity.FullPath = string.IsNullOrEmpty(parent.FullPath)
                            ? entity.Kod.PadLeft(2, '0')
                            : $"{parent.FullPath}.{entity.Kod.PadLeft(2, '0')}";
                    }
                }
                else
                {
                    entity.FullPath = entity.Kod.PadLeft(2, '0');
                }
            }
            catch
            {
                entity.FullPath = entity.Kod.PadLeft(2, '0');
            }
        }

        private async Task UpdateChildrenFullPathsAsync(long parentId, CancellationToken cancellationToken)
        {
            try
            {
                var children = await GetChildrenAsync(parentId, cancellationToken);

                foreach (var child in children)
                {
                    await GenerateAndSetFullPathAsync(child, cancellationToken);
                    await _isGrubuWriteRepository.UpdateAsync(child);
                    await UpdateChildrenFullPathsAsync(child.Id, cancellationToken);
                }

                await _isGrubuWriteRepository.SaveAsync();
            }
            catch
            {
                // Ignore errors in recursive updates
            }
        }

        #endregion
    }
}