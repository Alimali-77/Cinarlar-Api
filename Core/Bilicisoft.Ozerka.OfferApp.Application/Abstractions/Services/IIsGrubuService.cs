// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Abstractions\Services\IIsGrubuService.cs
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IIsGrubuService
    {
        // Basic CRUD
        Task<(int totalCount, List<IsGrubu> datas)> GetFilterAsync(int page, int size, IsGrubuSearchModel searchModel, CancellationToken cancellationToken);
        Task<IsGrubu> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(IsGrubu model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(IsGrubu model, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);

        // Enhanced Tree Operations
        Task<List<IsGrubuEnhancedTreeVM>> GetEnhancedTreeByProjeIdAsync(long projeId, CancellationToken cancellationToken);
        Task<List<IsGrubuTreeVM>> GetTreeByProjeIdAsync(long projeId, CancellationToken cancellationToken);
        Task<List<IsGrubuDropdownVM>> GetDropdownByProjeIdAsync(long projeId, CancellationToken cancellationToken);
        Task<List<IsGrubu>> GetByProjeIdAsync(long projeId, CancellationToken cancellationToken);
        Task<List<IsGrubu>> GetChildrenAsync(long parentId, CancellationToken cancellationToken);
        Task<List<IsGrubu>> GetAllChildrenRecursiveAsync(long parentId, CancellationToken cancellationToken);
        Task<List<IsGrubu>> GetParentChainAsync(long isGrubuId, CancellationToken cancellationToken);

        // Bulk Tree Operations
        Task<IsGrubuBulkOperationResponse> BulkCreateTreeAsync(IsGrubuBulkTreeCreateModel model, CancellationToken cancellationToken);
        Task<IsGrubuBulkOperationResponse> BulkMoveAsync(IsGrubuBulkMoveModel model, CancellationToken cancellationToken);
        Task<IsGrubuBulkOperationResponse> BulkDeleteAsync(IsGrubuBulkDeleteModel model, CancellationToken cancellationToken);
        Task<IsGrubuBulkOperationResponse> CloneTreeAsync(IsGrubuTreeCloneModel model, CancellationToken cancellationToken);

        // Tree Validation and Management
        Task<IsGrubuTreeValidationResult> ValidateTreeStructureAsync(IsGrubuBulkTreeCreateModel model, CancellationToken cancellationToken);
        Task<bool> ValidateHierarchyAsync(long projeId, CancellationToken cancellationToken);
        Task<bool> UpdateHierarchyAsync(long projeId, CancellationToken cancellationToken);
        Task<string> GenerateFullPathAsync(long id, CancellationToken cancellationToken);

        // Single Item Tree Operations
        Task<bool> MoveAsync(long id, long? newParentId, int newSira, CancellationToken cancellationToken);

        // Template Operations
        Task<List<IsGrubuEnhancedTemplateModel>> GetAvailableTemplatesAsync(CancellationToken cancellationToken);
        Task<bool> CreateFromTemplateAsync(long projeId, string templateName, CancellationToken cancellationToken);
        Task<bool> SaveAsTemplateAsync(long projeId, string templateName, string description, string category, CancellationToken cancellationToken);

        // Import/Export Operations
        Task<IsGrubuTreeExportModel> ExportTreeAsync(long projeId, CancellationToken cancellationToken);
        Task<IsGrubuBulkOperationResponse> ImportTreeAsync(IsGrubuTreeImportModel model, CancellationToken cancellationToken);

        // Search and Analysis
        Task<List<IsGrubu>> SearchAsync(IsGrubuSearchModel searchModel, CancellationToken cancellationToken);
        Task<List<IsGrubuEnhancedTreeVM>> SearchTreeAsync(IsGrubuTreeSearchModel searchModel, CancellationToken cancellationToken);
        Task<IsGrubuStatisticsVM> GetStatisticsAsync(long projeId, CancellationToken cancellationToken);
        Task<bool> CanDeleteAsync(long id, CancellationToken cancellationToken);
        Task<int> GetPozCountAsync(long isGrubuId, bool includeChildren, CancellationToken cancellationToken);
        Task<List<IsGrubu>> GetByLevelAsync(long projeId, int level, CancellationToken cancellationToken);
    }
}